$("#leftside-navigation .sub-menu > a").click(function (e) {
    $("#leftside-navigation ul ul").slideUp(),
        $(this).next().is(":visible") || $(this).next().slideDown(),
        e.stopPropagation();
});

    document.getElementById("sidebarToggle").addEventListener("click", function () {
        var sidebar = document.querySelector('.sidebar');
    sidebar.classList.toggle('collapsed'); // Toggle the collapsed class
    });

document.getElementById("sidebarToggle").addEventListener("click", function () {
    var sidebar = document.querySelector('.sidebar');
    sidebar.classList.toggle('close'); // Toggles the closed state
    // Make sure the opacity remains full
    sidebar.style.opacity = '1';
});


document.querySelectorAll('.dropdown-toggle').forEach(item => {
    item.addEventListener('click', function (e) {
        e.preventDefault(); // Prevent the default anchor behavior
        const dropdownMenu = this.nextElementSibling;
        if (dropdownMenu.style.display === "block") {
            dropdownMenu.style.display = "none";
            this.classList.remove('active'); // Change to 'active' for clarity
        } else {
            dropdownMenu.style.display = "block";
            this.classList.add('active'); // Change to 'active' for clarity
        }
    });
});




if ('Notification' in window && navigator.serviceWorker) {
    Notification.requestPermission().then(permission => {
        if (permission === "granted") {
            console.log("Notification permission granted.");
        }
    });
}


if ('serviceWorker' in navigator && 'PushManager' in window) {
    navigator.serviceWorker.ready.then(function (registration) {
        registration.pushManager.subscribe({
            userVisibleOnly: true,
            applicationServerKey: 'BE6qe-HRrHoMYEY_SLGV8Pr82zy4KoetJGRI-AAJIfZGjIcpuIVQhBbWdJQjkAZy_p5ZO0oDCdbW2QLfeGMww-c'  // You need the public VAPID key here
        })
            .then(function (subscription) {
                // Send the subscription object to your server to store
                console.log('User is subscribed:', subscription);
                // Send the subscription to your server to store for future push notifications
            })
            .catch(function (error) {
                console.error('Failed to subscribe the user:', error);
            });
    });
}
