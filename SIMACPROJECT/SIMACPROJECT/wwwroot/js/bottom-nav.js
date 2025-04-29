window.onload = function () {
    let buttons = document.querySelectorAll('.nav-button');
    let path = window.location.pathname; // Get current page URL

    // Define URL patterns for each tab
    if (path.includes("Status")) {
        buttons[0].classList.add("active");
    } else if (path.includes("Roles")) {
        buttons[1].classList.add("active");
    } else if (path.includes("History")) {
        buttons[2].classList.add("active");
    } else if (path.includes("Analytics")) {
        buttons[3].classList.add("active");
    } else if (path.includes("SendNotifications")) {
        buttons[4].classList.add("active");
    }
};

// Function to store active tab when clicking a button
function switchTab(index) {
    localStorage.setItem("activeTab", index); 
    switch (index) {
        case 0:
            window.location.href = "/System/Status"; 
            break;
        case 1:
            window.location.href = "/System/Roles";
            break;
        case 2:
            window.location.href = "/System/History";
            break;
        case 3:
            window.location.href = "/System/Analytics";
            break;
        case 4:
            window.location.href = "/System/SendNotifications";
            break;
    }
}

