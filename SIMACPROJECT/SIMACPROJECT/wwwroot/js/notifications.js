function showToast(message) {
    const container = document.getElementById("toastContainer");
    const toast = document.createElement("div");
    toast.innerText = message;
    toast.style.cssText = "background:#333;color:#fff;padding:10px;margin-top:5px;border-radius:5px;";
    container.appendChild(toast);
    setTimeout(() => toast.remove(), 4000);
}

//// Simulate pop-up notifications (hardcoded for now)
//setTimeout(() => showToast("Welcome to the site!"), 1000);
//setTimeout(() => showToast("You have a new message."), 5000);