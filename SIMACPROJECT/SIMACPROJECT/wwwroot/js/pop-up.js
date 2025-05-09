// This is a Notification Pop-Up system that will exist in every System page

function showNotification(message, type) {
    // Create notification element
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.textContent = message;

    // Top-right position
    notification.style.position = 'fixed';
    notification.style.top = `100px`;
    notification.style.right = `20px`;
    notification.style.padding = '12px 24px';
    notification.style.borderRadius = '5px';
    notification.style.color = 'white';
    notification.style.zIndex = '1000';
    notification.style.boxShadow = '0 2px 10px rgba(0,0,0,0.2)';
    notification.style.transition = 'transform 0.3s ease, opacity 0.3s ease';
    notification.style.transform = 'translateX(120%)'; // Start off-screen
    notification.style.opacity = '0';

    // Set colors based on type
    const colors = {
        info: '#2196F3',      // Blue
        warning: '#FF9800',   // Orange
        success: '#4CAF50',   // Green
        error: '#F44336'      // Red
    };
    notification.style.backgroundColor = colors[type] || '#555';

    document.body.appendChild(notification);

    // Animate in
    setTimeout(() => {
        notification.style.transform = 'translateX(0)';
        notification.style.opacity = '1';
    }, 10);

    // Auto-remove after 5 seconds
    setTimeout(() => {
        notification.style.opacity = '0';
        notification.style.transform = 'translateX(120%)';
        setTimeout(() => notification.remove(), 300);
    }, 5000);
}

// Function to fetch and show a new notification
async function fetchAndShowNotification() {
    try {
        const [notificationRes, intervalRes] = await Promise.all([
            fetch('/api/notifications/random'),
            fetch('/api/notifications/interval')
        ]);

        if (notificationRes.ok) {
            const notification = await notificationRes.json();
            showNotification(notification.message, notification.type);
        }

        if (intervalRes.ok) {
            const interval = await intervalRes.json();
            return interval;
        }
    } catch (error) {
        console.error('Notification error:', error);
        return 30; // Default fallback interval
    }
}

// Set up random interval for notifications
fetchAndShowNotification();

// Set up recurring notifications
function startNotificationCycle() {
    fetch('/api/notifications/interval')
        .then(response => response.json())
        .then(interval => {
            setTimeout(() => {
                fetchAndShowNotification();
                startNotificationCycle();
            }, interval * 1000);
        })
        .catch(() => {
            // Fallback to 15s if API fails
            setTimeout(() => {
                fetchAndShowNotification();
                startNotificationCycle();
            }, 15000);
        });
}

// Start the cycle
startNotificationCycle();

// Helper function to fetch and show notification
async function fetchAndShowNotification() {
    try {
        const response = await fetch('/api/notifications/random');
        if (response.ok) {
            const notification = await response.json();
            showNotification(notification.message, notification.type);
        }
    } catch (error) {
        console.error('Error fetching notification:', error);
    }
}