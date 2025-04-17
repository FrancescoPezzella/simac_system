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
        if (!response.ok) throw new Error('Failed to load data');

        const result = await response.json();
        document.getElementById('chart-error').classList.add('d-none');
        renderChart(result);
    }
    catch (error) {
        console.error('Javascript error:', error);

        // Show error message
        const errorDiv = document.getElementById('chart-error');
        errorDiv.textContent = `Simulating errors: Unable to load ${metricType} data. Showing fallback (This is intentional)`;
        errorDiv.classList.remove('d-none');

        renderChart({
            labels: generateTimeLabels(),
            data: [0, 0, 0, 0, 0, 0, 0, 0, 0, 0], // Zero data as fallback
            unit: metricType === 'temperature' ? '°C' :
                metricType === 'disk' ? 'MB/s' : '%',
            average: 0
        });
    }
}

function renderChart({ labels, data, unit, average }) {
    const ctx = document.getElementById('lineChart').getContext('2d');

    // Destroy previous chart if exists
    if (window.metricChart) {
        window.metricChart.destroy();
    }

    // Chart configuration (minimal, with C# providing most data)
    window.metricChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: `Usage (${unit})`,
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