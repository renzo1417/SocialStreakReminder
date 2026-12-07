let motionLoad;
const mounted = new WeakSet();

function loadScript(path) {
    return new Promise(resolve => {
        const script = document.createElement("script");
        script.src = new URL(path, import.meta.url);
        script.onload = () => resolve(true);
        script.onerror = () => {
            script.remove();
            resolve(false);
        };
        document.head.append(script);
    });
}

async function loadMotion() {
    if (!window.gsap) await loadScript("../../lib/gsap/gsap.min.js");
    if (window.gsap && !window.ScrollTrigger) await loadScript("../../lib/gsap/ScrollTrigger.min.js");
    if (!window.gsap || !window.ScrollTrigger) motionLoad = undefined;
}

function bindDemos(root, signal, settle) {
    const checkIn = root.querySelector("[data-checkin-demo]");
    const action = checkIn.querySelector("[data-checkin-action]");
    const count = checkIn.querySelector("[data-checkin-count]");
    const status = checkIn.querySelector("[data-checkin-status]");
    action.hidden = false;
    action.addEventListener("click", () => {
        const checked = checkIn.toggleAttribute("data-checked");
        count.textContent = checked ? "128 days" : "127 days";
        status.textContent = checked ? "Check-in recorded" : "Ready to check in";
        action.textContent = checked ? "Undo" : "Done";
        settle(count);
    }, { signal });

    const reminders = root.querySelector("[data-reminder-demo]");
    const reminderPanels = [...reminders.querySelectorAll("[data-reminder-panel]")];
    for (const input of reminders.querySelectorAll("input")) {
        input.disabled = false;
        input.addEventListener("change", () => {
            const selected = Number(input.value);
            reminderPanels.forEach((panel, index) => { panel.hidden = index !== selected; });
            settle(reminderPanels[selected]);
        }, { signal });
    }

    const steps = [...root.querySelectorAll("[data-walkthrough-step]")];
    const panels = [...root.querySelectorAll("[data-walkthrough-panel]")];
    steps.forEach((step, index) => {
        step.disabled = false;
        step.addEventListener("click", () => {
            if (step.getAttribute("aria-pressed") === "true") return;

            steps.forEach((button, position) => {
                button.setAttribute("aria-pressed", String(position === index));
                panels[position].hidden = position !== index;
            });
            settle(panels[index]);
        }, { signal });
    });
}

function measureDisclosures(root) {
    const observer = new ResizeObserver(entries => {
        for (const { target, borderBoxSize } of entries) {
            const size = borderBoxSize[0].blockSize;
            if (size > 0) target.parentElement.style.setProperty("--answer-size", `${size}px`);
        }
    });

    for (const answer of root.querySelectorAll(".landing-faq-answer")) {
        observer.observe(answer);
        answer.parentElement.setAttribute("data-measured", "");
    }

    return observer;
}

function startEditorialMotion(root, gsap, scrollTrigger) {
    if (scrollTrigger) gsap.registerPlugin(scrollTrigger);

    const motion = gsap.matchMedia();
    const revealed = new WeakSet();
    const clearProps = "transform,opacity";
    let introPlayed = false;

    motion.add("(prefers-reduced-motion: no-preference)", context => {
        if (!introPlayed && window.scrollY < 20 && !window.location.hash) {
            gsap.timeline({ defaults: { duration: 0.64, ease: "power3.out", clearProps } })
                .from(".landing-title-line", { y: 24, opacity: 0.55, stagger: 0.075 }, 0)
                .from(".landing-title-mark", { scale: 0.88, opacity: 0.55, stagger: 0.075 }, 0.08)
                .from(".landing-intro > .landing-lead, .landing-hero-actions",
                    { y: 18, opacity: 0.65, stagger: 0.09 }, 0.16)
                .from(".landing-dashboard",
                    { y: 36, scale: 0.97, opacity: 0.65, duration: 0.84, ease: "power4.out" }, 0.2)
                .from(".hero-stage .landing-sticker, .hero-flame",
                    { y: 14, scale: 0.84, opacity: 0.55, stagger: 0.07, ease: "back.out(1.35)" }, 0.34);
        }
        introPlayed = true;

        if (!scrollTrigger) return;

        context.add("reveal", groups => {
            const targets = [];
            for (const group of groups) {
                if (revealed.has(group)) continue;
                revealed.add(group);
                targets.push(...group.querySelectorAll(group.dataset.landingReveal));
            }
            if (!targets.length) return;

            gsap.from(targets, {
                y: 14,
                opacity: 0.7,
                duration: 0.54,
                ease: "power3.out",
                stagger: 0.07,
                clearProps
            });
        });

        const groups = [...root.querySelectorAll("[data-landing-reveal]")].filter(group => !revealed.has(group));
        if (groups.length) {
            scrollTrigger.batch(groups, { start: "top 87%", once: true, onEnter: context.reveal });
        }
    }, root);

    return motion;
}

export async function start(root) {
    if (!root?.isConnected || mounted.has(root)) return;
    mounted.add(root);

    const events = new AbortController();
    const reduced = window.matchMedia("(prefers-reduced-motion: reduce)");
    const animations = new Map();
    function settle(element) {
        animations.get(element)?.cancel();
        if (reduced.matches) return;

        const animation = element.animate(
            [{ opacity: 0.74, translate: "0 5px" }, { opacity: 1, translate: "0 0" }],
            { duration: 180, easing: "cubic-bezier(.2,.72,.3,1)" }
        );
        animations.set(element, animation);
        animation.onfinish = () => animations.delete(element);
    }

    bindDemos(root, events.signal, settle);
    const disclosureObserver = measureDisclosures(root);
    let editorial;

    function cancelDemos() {
        for (const animation of animations.values()) animation.cancel();
        animations.clear();
    }
    reduced.addEventListener("change", cancelDemos, { signal: events.signal });

    // Blazor may remove the route before its server-side interop can run.
    const removal = new MutationObserver(() => {
        if (root.isConnected) return;
        events.abort();
        cancelDemos();
        disclosureObserver.disconnect();
        editorial?.revert();
        removal.disconnect();
        mounted.delete(root);
    });
    removal.observe(document.body, { childList: true, subtree: true });

    await (motionLoad ??= loadMotion());
    if (window.gsap && root.isConnected) {
        editorial = startEditorialMotion(root, window.gsap, window.ScrollTrigger);
    }
}
