const charts = {};

export function renderChart(canvasId, type, labels, values, colors, options = {}) {
    if (typeof Chart === "undefined") return;

    if (charts[canvasId]) {
        charts[canvasId].destroy();
        delete charts[canvasId];
    }

    const canvas = document.getElementById(canvasId);
    if (!canvas) return;

    const dataset = {
        data: values,
        backgroundColor: colors,
        borderColor: type === "line" ? colors[0] : colors,
        borderWidth: type === "line" ? 2 : 1,
        fill: type === "line",
        tension: 0.3
    };

    if (type === "bar") {
        dataset.borderRadius = 6;
    }

    charts[canvasId] = new Chart(canvas, {
        type,
        data: {
            labels,
            datasets: [dataset]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: options.legendPosition ?? "bottom",
                    display: options.showLegend ?? type !== "bar"
                }
            },
            scales: type === "line" || type === "bar"
                ? {
                    y: {
                        beginAtZero: true,
                        max: options.yMax,
                        ticks: options.yTicks
                    }
                }
                : undefined
        }
    });
}

export function destroyAll() {
    Object.keys(charts).forEach(id => {
        charts[id].destroy();
        delete charts[id];
    });
}
