if ('serviceWorker' in navigator && 'PushManager' in window) {
    navigator.serviceWorker.register('/sw.js').then(reg => {
        console.log("Service Worker Registered", reg);

        // Request Notification Permission
        Notification.requestPermission().then(permission => {
            if (permission === "granted") {
                subscribeToPushNotifications();
            }
        });
    });
}

function subscribeToPushNotifications() {
    navigator.serviceWorker.ready.then(reg => {
        reg.pushManager.subscribe({
            userVisibleOnly: true,
            applicationServerKey: "YOUR_PUBLIC_VAPID_KEY"
        }).then(sub => {
            fetch('/Ojts/SaveSubscription', {
                method: 'POST',
                body: JSON.stringify(sub),
                headers: { 'Content-Type': 'application/json' }
            });
        });
    });
}
