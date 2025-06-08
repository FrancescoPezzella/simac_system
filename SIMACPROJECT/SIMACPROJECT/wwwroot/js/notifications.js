window.addEventListener("DOMContentLoaded", () => {

    const sendAllCheckbox = document.getElementById("sendAllCheckbox");
    const usernameInputsContainer = document.getElementById("usernameInputsContainer");
    const allUsernames = window.allUsernamesFromServer || [];

    if (sendAllCheckbox && usernameInputsContainer) {
        const roleDropdown = document.querySelector("select[name='SelectedRole']");

        sendAllCheckbox.addEventListener("change", () => {
            usernameInputsContainer.innerHTML = "";

            const sendAllFlag = document.getElementById("sendAllFlag");
            sendAllFlag.value = sendAllCheckbox.checked ? "true" : "false";

            if (sendAllCheckbox.checked) {
                allUsernames.forEach(username => {
                    const input = document.createElement("input");
                    input.type = "hidden";
                    input.name = "SelectedUsernames";
                    input.value = username;
                    usernameInputsContainer.appendChild(input);
                });

                const roleDropdown = document.querySelector("select[name='SelectedRole']");
                if (roleDropdown) roleDropdown.selectedIndex = 0;
            }
        });


    }


    const sortNameBtn = document.getElementById("sort-name");
    const filterInput = document.getElementById("usernameFilter");
    const roleFilter = document.getElementById("roleFilter");
    const userEntries = document.querySelectorAll(".user-entry");
    const usernameButtons = [...document.querySelectorAll(".username-btn")];
    let isAscending = true;

    // sort by Name (toggle A-Z and Z-A)
    sortNameBtn.addEventListener("click", () => {
        const sorted = [...usernameButtons].sort((a, b) => {
            const nameA = a.textContent.trim().toLowerCase();
            const nameB = b.textContent.trim().toLowerCase();
            return isAscending ? nameA.localeCompare(nameB) : nameB.localeCompare(nameA);
        });

        const container = document.querySelector(".row.g-2");
        sorted.forEach(btn => container.appendChild(btn.closest(".col-md-4")));
        isAscending = !isAscending;
    });

    // filter function (username + role)
    const filterUsers = () => {
        const search = filterInput?.value.toLowerCase() || "";
        const selectedRole = roleFilter?.value || "";

        userEntries.forEach(entry => {
            const btn = entry.querySelector(".username-btn");
            const username = btn.textContent.toLowerCase();
            const role = btn.getAttribute("data-role");

            const matchName = username.includes(search);
            const matchRole = selectedRole === "" || role === selectedRole;

            entry.style.display = (matchName && matchRole) ? "block" : "none";
        });
    };

    filterInput?.addEventListener("input", filterUsers);
    roleFilter?.addEventListener("change", filterUsers);
});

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
            selected.push(username);
            localStorage.setItem("selectedUsernames", JSON.stringify(selected));
            btn.classList.add("active");
        }
    });
});

// Send emails to selected users
const sendEmailBtn = document.getElementById("send-selected-users");

sendEmailBtn?.addEventListener("click", async () => {
    const selectedUsernames = JSON.parse(localStorage.getItem("selectedUsernames") || "[]");

    if (!selectedUsernames.length) {
        alert("Please select at least one user.");
        return;
    }

    const token = document.querySelector('#token-container input[name="__RequestVerificationToken"]')?.value;

    const response = await fetch("/WebSystem/Notifications?handler=SendEmailToSpecificUsers", {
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
        alert("Something went wrong:\n" + errText);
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

