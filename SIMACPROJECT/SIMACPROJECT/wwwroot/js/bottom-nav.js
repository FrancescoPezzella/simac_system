window.onload = function () {
    let buttons = document.querySelectorAll('.nav-button');
    let path = window.location.pathname;

    const tabMap = {
        "/WebSystem/Status": 0,
        "/WebSystem/Roles": 1,
        "/WebSystem/History": 2,
        "/WebSystem/Analytics": 3,
        "/WebSystem/Notifications": 4
    };

    let activeIndex = -1;
    for (const [url, index] of Object.entries(tabMap)) {
        if (path.includes(url.split('/').pop())) {
            activeIndex = index;
            break;
        }
    }

    buttons.forEach((button, index) => {
        if (button.onclick.toString().includes(`switchTab(${activeIndex})`)) {
            button.classList.add("active");
        }
    });

    const savedScroll = localStorage.getItem("scrollPosition");
    if (savedScroll) {
        window.scrollTo(0, parseInt(savedScroll));
    }
};

function switchTab(index) {
    const buttons = document.querySelectorAll('.nav-button');
    localStorage.setItem("lastClickedButtonIndex", Array.from(buttons).findIndex(btn =>
        btn.onclick.toString().includes(`switchTab(${index})`)
    ));

    localStorage.setItem("scrollPosition", window.scrollY);

    switch (index) {
        case 0: window.location.href = "/WebSystem/Status"; break;
        case 1: window.location.href = "/WebSystem/Roles"; break;
        case 2: window.location.href = "/WebSystem/History"; break;
        case 3: window.location.href = "/WebSystem/Analytics"; break;
        case 4: window.location.href = "/WebSystem/Notifications"; break;
    }
}

