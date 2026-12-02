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

    window.streaks = {
        notifications: {
            status: notificationStatus,
            request: () => notificationStatus() === "unsupported" ? "unsupported" : Notification.requestPermission(),
            show: showNotification
        }
    };
})();
