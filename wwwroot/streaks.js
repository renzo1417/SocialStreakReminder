(() => {
    const delivered = new Set();

    function notificationStatus() {
        return window.isSecureContext && "Notification" in window ? Notification.permission : "unsupported";
    }

    async function showNotification(tag, title, body) {
        if (notificationStatus() !== "granted" || delivered.has(tag)) return;

        const options = { body, tag, icon: "/assets/brand.svg" };
        try {
            if ("serviceWorker" in navigator) {
                await navigator.serviceWorker.register("/notification-worker.js");
                const worker = await navigator.serviceWorker.ready;
                await worker.showNotification(title, options);
            } else {
                new Notification(title, options);
            }
            delivered.add(tag);
        } catch {
            // Alerts remain visible in the app if the browser cannot display the notification.
        }
    }

    function readAuthHash() {
        const raw = window.location.hash;
        if (!raw || raw.length <= 1) return null;

        const params = new URLSearchParams(raw.slice(1));
        const accessToken = params.get("access_token");
        const error = params.get("error_description") || params.get("error");
        if (!accessToken && !error) return null;

        const result = {
            accessToken,
            refreshToken: params.get("refresh_token"),
            expiresIn: Number(params.get("expires_in") || "3600"),
            type: params.get("type"),
            error
        };
        history.replaceState(null, "", window.location.pathname + window.location.search);
        return result;
    }

    window.streaks = {
        auth: {
            readHash: readAuthHash
        },
        notifications: {
            status: notificationStatus,
            request: () => notificationStatus() === "unsupported" ? "unsupported" : Notification.requestPermission(),
            show: showNotification
        }
    };
})();
