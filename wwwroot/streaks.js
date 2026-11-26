(() => {
    const prefix = "social-streak-reminder:v1:";
    const sessionKey = prefix + "session";
    const noticeKey = prefix + "notices";
    const sameOriginLock = (name, action) => navigator.locks
        ? navigator.locks.request(prefix + name, action)
        : Promise.resolve().then(action);

    function read(profile) {
        const stored = localStorage.getItem(prefix + profile);
        return stored ? JSON.parse(stored) : null;
    }

    function write(profile, version, data) {
        return sameOriginLock(profile, () => {
            const existing = read(profile);
            if ((existing?.version ?? 0) !== version) return false;
            localStorage.setItem(prefix + profile, JSON.stringify({ version: version + 1, data }));
            return true;
        });
    }

    function notificationStatus() {
        return window.isSecureContext && "Notification" in window ? Notification.permission : "unsupported";
    }

    async function showNotification(tag, title, body) {
        if (notificationStatus() !== "granted") return;

        await sameOriginLock("notices", async () => {
            const delivered = JSON.parse(localStorage.getItem(noticeKey) ?? "[]");
            if (delivered.includes(tag)) return;

            const options = { body, tag, icon: "/assets/brand.svg" };
            try {
                if ("serviceWorker" in navigator) {
                    await navigator.serviceWorker.register("/notification-worker.js");
                    const worker = await navigator.serviceWorker.ready;
                    await worker.showNotification(title, options);
                } else {
                    new Notification(title, options);
                }
                localStorage.setItem(noticeKey, JSON.stringify([...delivered.slice(-199), tag]));
            } catch {
                // Alerts remain visible in the app if the browser cannot display the notification.
            }
        });
    }

    window.streaks = {
        session: () => {
            const selected = sessionStorage.getItem(sessionKey);
            return selected === "sample" || selected === "new" ? selected : null;
        },
        select: profile => {
            if (profile) sessionStorage.setItem(sessionKey, profile);
            else sessionStorage.removeItem(sessionKey);
        },
        read,
        write,
        seed: (profile, data) => write(profile, 0, data),
        notifications: {
            status: notificationStatus,
            request: () => notificationStatus() === "unsupported" ? "unsupported" : Notification.requestPermission(),
            show: showNotification
        }
    };
})();
