document.addEventListener('DOMContentLoaded', function () {
    initializeGPUMonitorChart();
});

function initializeGPUMonitorChart() {
    const ctx = document.getElementById('lineChart').getContext('2d');
    window.gpuChart = new Chart(ctx, getGPUChartConfig());
}

function getGPUChartConfig() {
    // Get current hour (24h format)
    const now = new Date();
    const currentHour = now.getHours();

    // Generate labels for last 6 hours (e.g., ["18:00", "19:00", ... "23:00"])
    const labels = Array.from({ length: 6 }, (_, i) => {
        const hour = currentHour - 5 + i;
        return `${hour < 0 ? 24 + hour : hour}:00`;
    });

    // Mock GPU utilization data (percentages)
    const gpuData = [65, 72, 68, 55, 60, 75]; // Last 6 hours data

    return {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'GPU Utilization %',
                data: gpuData,
                backgroundColor: 'rgba(75, 192, 192, 0.2)',
                borderColor: 'rgba(75, 192, 192, 1)',
                borderWidth: 2,
                tension: 0.1,
                fill: true,
                pointBackgroundColor: 'rgba(75, 192, 192, 1)',
                pointRadius: 5,
                pointHoverRadius: 7,
                pointBorderColor: '#fff'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'top',
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return `${context.dataset.label}: ${context.raw}%`;
                        }
                    }
                },
                annotation: {
                    annotations: {
                        avgLine: {
                            type: 'line',
                            yMin: average(gpuData),
                            yMax: average(gpuData),
                            borderColor: 'rgb(255, 99, 132)',
                            borderWidth: 2,
                            borderDash: [6, 6],
                            label: {
                                content: `Average: ${average(gpuData).toFixed(1)}%`,
                                enabled: true,
                                position: 'right'
                            }
                        }
                    }
                }
            },
            scales: {
                y: {
                    min: 0,
                    max: 100,
                    ticks: {
                        callback: function (value) {
                            return value + '%';
                        }
                    },
                    grid: {
                        drawOnChartArea: true,
                        color: 'rgba(0, 0, 0, 0.05)'
                    }
                },
                x: {
                    grid: {
                        drawOnChartArea: false
                    }
                }
            }
        }
    };
}

// Helper function to calculate average
function average(arr) {
    return arr.reduce((a, b) => a + b, 0) / arr.length;
}