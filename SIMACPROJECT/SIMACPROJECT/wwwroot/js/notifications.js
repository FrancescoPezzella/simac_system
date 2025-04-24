//function showToast(message) {
//    const container = document.getElementById("toastContainer");
//    const toast = document.createElement("div");
//    toast.innerText = message;
//    toast.style.cssText = "background:#333;color:#fff;padding:10px;margin-top:5px;border-radius:5px;";
//    container.appendChild(toast);
//    setTimeout(() => toast.remove(), 4000);
//}

////// Simulate pop-up notifications (hardcoded for now)
////setTimeout(() => showToast("Welcome to the site!"), 1000);
////setTimeout(() => showToast("You have a new message."), 5000);


    //// Make sure the SignalR connection persists across pages
    //const connection = new signalR.HubConnectionBuilder()
    //    .withUrl("/notificationHub") // Make sure the Hub URL is correct
    //    .build();

    //// Start the connection when the page is loaded
    //connection.start()
    //    .then(() => {
    //        console.log("SignalR connected.");
    //    })
    //    .catch(err => console.error("Error while starting connection: " + err));

    //// Listen for 'ReceiveNotification' event
    //connection.on("ReceiveNotification", function (message) {
    //    // Store the message in sessionStorage to persist across page loads
    //    sessionStorage.setItem("latestNotification", message);
    //});

    //// After the page is loaded, show the toast if a notification is in sessionStorage
    //window.onload = function() {
    //    const message = sessionStorage.getItem("latestNotification");

    //    if (message) {
    //        // Show the toast with a delay
    //        setTimeout(() => {
    //            showToast(message);
    //            // Clear the stored message so it won't show again on refresh
    //            sessionStorage.removeItem("latestNotification");
    //        }, 2000);  // Delay the toast by 2 seconds after the page is loaded
    //    }
    //};

    //// Function to show a toast message
    //function showToast(message) {
    //    // Create a toast element
    //    const toast = document.createElement('div');
    //    toast.classList.add('toast');
    //    toast.textContent = message;

    //    // Append the toast to the body
    //    document.body.appendChild(toast);

    //    // Automatically remove the toast after 5 seconds
    //    setTimeout(() => {
    //        toast.remove();
    //    }, 5000);
//}


src="https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/6.0.0/signalr.min.js"

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")
    .build();

connection.on("ReceiveNotification", (title, message) => {
    if (Notification.permission === "granted") {
        new Notification(title, { body: message });
    } else if (Notification.permission !== "denied") {
        Notification.requestPermission().then(permission => {
            if (permission === "granted") {
                new Notification(title, { body: message });
            }
        });
    }
});

connection.start().catch(err => console.error(err.toString()));



