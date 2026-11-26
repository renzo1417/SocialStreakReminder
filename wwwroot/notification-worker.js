self.addEventListener("notificationclick", event => {
    event.notification.close();
    const path = new URL("/app/alerts", self.location.origin).href;
    event.waitUntil(self.clients.matchAll({ type: "window", includeUncontrolled: true }).then(async clients => {
        const app = clients.find(client => new URL(client.url).pathname.startsWith("/app"));
        if (app) {
            await app.navigate(path);
            return app.focus();
        }
        return self.clients.openWindow(path);
    }));
});
