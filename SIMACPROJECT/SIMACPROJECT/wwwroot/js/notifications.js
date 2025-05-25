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

    const response = await fetch("SendNotifications?handler=SendEmailToSpecificUsers", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "RequestVerificationToken": document.querySelector('input[name="__RequestVerificationToken"]').value
        },
        body: JSON.stringify(selectedUsernames)
    });

    if (!response.ok) {
        alert("Something went wrong with the request.");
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
document.addEventListener("DOMContentLoaded", () => {
    const templates = {
        welcome: {
            subject: "Welcome to the Platform!",
            message: "Welcome to our Camis Security System! We are happy to have you as our user and hoping to provide you the best service. If you have some questions, run into a problem - contact us, we are happy to help you and improve your experience"
        },
        reminder: {
            subject: "Update reminder",
            message: "Dear User, We would like to inform you that our system will be under maintenance for system update. Maintenance Window:Today from 18:00 to approximately 21:00(UTC). We appreciate your understanding and patience.If you have any questions, feel free to contact our support team. Best regards, The Camis Team"
        }
    };

    const subjectInput = document.getElementById("emailSubject");
    const messageInput = document.getElementById("emailMessage");

    // Apply template on card click
    document.querySelectorAll(".template-card").forEach(card => {
        card.addEventListener("click", () => {
            const templateId = card.dataset.templateId;
            const template = templates[templateId];
            if (template) {
                subjectInput.value = template.subject;
                messageInput.value = template.message;
            }

            document.querySelectorAll(".template-card").forEach(c => c.classList.remove("border-primary"));
            card.classList.add("border-primary");
        });
    });

    // "Read more" toggle
    document.querySelectorAll(".read-more-link").forEach(link => {
        link.addEventListener("click", (e) => {
            e.preventDefault();
            const cardBody = link.closest(".card-body");
            const shortText = cardBody.querySelector(".short-text");
            const fullText = cardBody.querySelector(".full-text");

            if (fullText.classList.contains("d-none")) {
                fullText.classList.remove("d-none");
                shortText.classList.add("d-none");
                link.textContent = "Show less";
            } else {
                fullText.classList.add("d-none");
                shortText.classList.remove("d-none");
                link.textContent = "Read more";
            }
        });
    });
});

