document.addEventListener('DOMContentLoaded', function () {
    // Initialize with default dataset (GPU)
    loadChartData('gpu');

    // Setup dropdown listeners
    document.querySelectorAll('[data-metric]').forEach(item => {
        item.addEventListener('click', function (e) {
            e.preventDefault();
            loadChartData(this.dataset.metric);
        });
    });
});

async function loadChartData(metricType) {
    try {
        const response = await fetch(`/api/metrics/${metricType}`);

        if (!response.ok) {
            // Try to get error details from response
            let errorMsg = `Simulating errors: Unable to load ${metricType} data`;

            try {
                const errorResponse = await response.json();
                if (errorResponse.error) {
                    errorMsg = errorResponse.error;

                    // Include additional fields if they exist
                    if (errorResponse.retryAfter) {
                        errorMsg += ` (retry after ${errorResponse.retryAfter} seconds)`;
                    }
                    if (errorResponse.maintenanceWindow) {
                        errorMsg += ` - ${errorResponse.maintenanceWindow}`;
                    }
                }
            } catch (e) {
                console.log('Could not parse error details', e);
            }

            throw new Error(errorMsg);
        }

        const result = await response.json();
        document.getElementById('chart-error').classList.add('d-none');
        renderChart(result, metricType);
    }
    catch (error) {
        console.error('API error:', error);

        // Show error message from controller
        const errorDiv = document.getElementById('chart-error');
        errorDiv.textContent = error.message; // Shows the server's error message
        errorDiv.classList.remove('d-none');

        renderChart({
            labels: generateTimeLabels(),
            data: [0, 0, 0, 0, 0, 0, 0, 0, 0, 0],
            unit:
                metricType === 'temperature' ? '°C' :
                metricType === 'memory' ? '%' :
                metricType === 'disk' ? 'MB/s' :
                metricType === 'devices' ? '' : '%',
            average: 0
        }, metricType);
    }
}

function renderChart({ labels, data, unit, average }, metricType) {
    const ctx = document.getElementById('lineChart').getContext('2d');

    // Destroy previous chart if exists
    if (window.metricChart) {
        window.metricChart.destroy();
    }

    // Chart configuration
    window.metricChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: metricType === 'devices' ? `Disconnected Devices` : `Usage (${unit})`,
                data: data,
                backgroundColor: 'rgba(54, 162, 235, 0.2)',
                borderColor: 'rgba(54, 162, 235, 1)',
                borderWidth: 2,
                tension: 0.1,
                fill: true
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { position: 'top' },
                tooltip: {
                    callbacks: {
                        label: (ctx) => `${ctx.raw}${unit}`
                    }
                },
                annotation: {
                    annotations: {
                        avgLine: {
                            type: 'line',
                            yMin: average,
                            yMax: average,
                            borderColor: 'rgb(255, 99, 132)',
                            borderWidth: 2,
                            borderDash: [6, 6],
                            label: {
                                content: `Avg: ${average.toFixed(1)}${unit}`,
                                enabled: true
                            }
                        }
                    }
                }
            },
            scales: {
                y: { beginAtZero: true }
            }
        }
    });
}