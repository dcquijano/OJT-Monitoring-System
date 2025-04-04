


self.addEventListener('push', event => {
    const data = event.data.json();  // Parse the data from the push event

    // Display the notification
    self.registration.showNotification(data.title, {
        body: data.body,
        icon: '/icon.png'  // You can set an icon here
    });
});


if ('serviceWorker' in navigator && 'PushManager' in window) {
    navigator.serviceWorker.ready.then(function (registration) {
        return registration.pushManager.subscribe({
            userVisibleOnly: true,      // This ensures that the notification is visible to the user
            applicationServerKey: 'BE6qe-HRrHoMYEY_SLGV8Pr82zy4KoetJGRI-AAJIfZGjIcpuIVQhBbWdJQjkAZy_p5ZO0oDCdbW2QLfeGMww-c'  // VAPID Public Key
        });
    }).then(function (subscription) {
        // Send subscription to the server to store it
        fetch('/saveSubscription', {
            method: 'POST',
            body: JSON.stringify(subscription),
            headers: {
                'Content-Type': 'application/json'
            }
        });
    }).catch(function (error) {
        console.error('Subscription failed:', error);
    });
}
