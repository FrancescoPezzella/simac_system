//all these console logs for us to see if it really working or is it stuck somewhere in the proccess

(function () {
    if (window.statusRefreshInitialized) {
        console.log("Already initialized. Skipping.");
        return;
    }

    window.statusRefreshInitialized = true;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/systemStatusHub")
        .build();

    window.statusConnection = connection;
    window.lastUpdateTime = 0;
    let isUpdating = false;

    const handlerId = Math.floor(Math.random() * 10000);
    console.log("📌 Handler ID:", handlerId);

    const receiveUpdateHandler = () => {
        const now = Date.now();
        const secondsSinceLast = Math.floor((now - window.lastUpdateTime) / 1000);

        console.log(`📡 Handler #${handlerId}: SignalR update received`);

        if (isUpdating) {
            console.log(`🚫 Handler #${handlerId}: Update already in progress, skipping.`);
            return;
        }

        if (window.lastUpdateTime !== 0 && secondsSinceLast < 15) {
            console.log(`⏱ Handler #${handlerId}: Skipping update (${secondsSinceLast}s since last)`);
            return;
        }

        console.log(`🔁 Handler #${handlerId}: Updating table...`);
        isUpdating = true;

        fetch('/System/Status?handler=Partial')
            .then(response => response.text())
            .then(html => {
                document.querySelector('#statusTable').innerHTML = html;
                console.log(`✅ Handler #${handlerId}: Table updated`);
            })
            .catch(err => console.error("⚠️ Fetch error:", err))
            .finally(() => {
                window.lastUpdateTime = Date.now();
                isUpdating = false;
                console.log(`🕒 Handler #${handlerId}: Ready for next update`);
            });
    };

    connection.on("ReceiveUpdate", receiveUpdateHandler);
    console.log(`🔗 Bound ReceiveUpdate to handler #${handlerId}`);

    connection.start()
        .then(() => {
            console.log("✅ SignalR connected");
            fetch('/System/Status?handler=Partial')
                .then(response => response.text())
                .then(html => {
                    document.querySelector('#statusTable').innerHTML = html;
                    console.log("🌐 Initial table load completed");
                })
                .catch(err => console.error("⚠️ Initial fetch error:", err));
        })
        .catch(err => console.error("❌ SignalR connection error:", err));
})();
