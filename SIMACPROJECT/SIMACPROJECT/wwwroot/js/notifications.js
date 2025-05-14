window.addEventListener("DOMContentLoaded", () => {

    // sorting
    const sortNameBtn = document.getElementById("sort-name");

    const usernameButtons = [...document.querySelectorAll(".username-btn")];
    let isAscending = true;

    // Sort by Name (toggle between A-Z and Z-A)
    sortNameBtn.addEventListener("click", () => {
        const sortedByName = [...usernameButtons].sort((a, b) => {
            const nameA = a.textContent.trim().toLowerCase();
            const nameB = b.textContent.trim().toLowerCase();

            return isAscending ? nameA > nameB ? 1 : -1 : nameA < nameB ? 1 : -1;
        });

        const container = document.querySelector(".row.g-2");
        sortedByName.forEach(button => container.appendChild(button.closest(".col-md-4")));

        isAscending = !isAscending;
    });
});

//update localstorage
const usernameBtnElements = document.querySelectorAll(".username-btn");

usernameBtnElements.forEach(btn => {
    const username = btn.textContent.trim();

    btn.addEventListener("click", () => {
        const selected = JSON.parse(localStorage.getItem("selectedUsernames") || "[]");

        if (selected.includes(username)) {
            const updated = selected.filter(u => u !== username);
            localStorage.setItem("selectedUsernames", JSON.stringify(updated));
            btn.classList.remove("active");
        } else {
            // Add username to the array
            selected.push(username);
            localStorage.setItem("selectedUsernames", JSON.stringify(selected));
            btn.classList.add("active");
        }
    });
});

// send emails
const sendEmailBtn = document.getElementById("send-selected-users");

sendEmailBtn.addEventListener("click", async () => {
    const selectedUsernames = JSON.parse(localStorage.getItem("selectedUsernames") || "[]");

    if (!selectedUsernames || selectedUsernames.length === 0) {
        alert("Please select at least one user.");
        return;
    }

    // to get the token from the hidden input inside the form
    const token = document.querySelector('#token-container input[name="__RequestVerificationToken"]')?.value;

    const response = await fetch("/System/Notifications?handler=SendEmailToSpecificUsers", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "RequestVerificationToken": token
        },
        body: JSON.stringify(selectedUsernames)
    });

    if (!response.ok) {
        const errText = await response.text();
        console.error("Request failed:", errText);
        alert("Something went wrong with the request:\n" + errText);
        return;
    }

    const result = await response.json();

    if (result.success) {
        alert(result.message);
        localStorage.clear();
        document.querySelectorAll(".username-btn.active").forEach(btn => btn.classList.remove("active"));
    } else {
        alert("Error: " + result.message);
    }
});
