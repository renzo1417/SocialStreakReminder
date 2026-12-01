let gsapLoad;

function loadGsap() {
    return new Promise(resolve => {
        const script = document.createElement("script");
        script.src = new URL("../../lib/gsap/gsap.min.js", import.meta.url);
        script.onload = () => resolve(window.gsap);
        script.onerror = () => {
            script.remove();
            gsapLoad = undefined;
            resolve();
        };
        document.head.append(script);
    });
}

export async function start(root) {
    if (!root?.isConnected) return;

    const gsap = await (gsapLoad ??= loadGsap());
    if (!gsap || !root.isConnected) return;

    const motion = gsap.matchMedia();
    const revealed = new WeakSet();
    const clearProps = "transform,opacity";
    let introPlayed = false;

    motion.add("(prefers-reduced-motion: no-preference)", context => {
        if (!introPlayed && window.scrollY < 20 && !window.location.hash) {
            gsap.timeline({ defaults: { duration: 0.64, ease: "power3.out", clearProps } })
                .from(".landing-title-line", { y: 24, opacity: 0.45, stagger: 0.075 }, 0)
                .from(".landing-intro > .landing-lead, .landing-hero-actions",
                    { y: 18, opacity: 0.58, stagger: 0.09 }, 0.16)
                .from(".landing-dashboard",
                    { y: 42, scale: 0.97, opacity: 0.58, duration: 0.84, ease: "power4.out" }, 0.2)
                .from(".hero-stage .landing-sticker, .hero-flame",
                    { y: 14, scale: 0.8, opacity: 0.45, stagger: 0.07, ease: "back.out(1.4)" }, 0.34);
        }
        introPlayed = true;

        context.add("reveal", group => {
            gsap.from(group.querySelectorAll(group.dataset.landingReveal), {
                y: 12,
                opacity: 0.5,
                duration: 0.55,
                ease: "power3.out",
                stagger: 0.065,
                clearProps
            });
        });

        const observer = new IntersectionObserver(entries => {
            for (const { isIntersecting, target } of entries) {
                if (!isIntersecting) continue;

                observer.unobserve(target);
                revealed.add(target);
                context.reveal(target);
            }
        }, { rootMargin: "0px 0px -10% 0px" });

        for (const group of root.querySelectorAll("[data-landing-reveal]")) {
            if (!revealed.has(group)) observer.observe(group);
        }

        return () => observer.disconnect();
    }, root);

    // Navigation can remove the landing page before Blazor can call into JavaScript.
    const removal = new MutationObserver(() => {
        if (root.isConnected) return;

        motion.revert();
        removal.disconnect();
    });
    removal.observe(root.parentNode, { childList: true });
}
