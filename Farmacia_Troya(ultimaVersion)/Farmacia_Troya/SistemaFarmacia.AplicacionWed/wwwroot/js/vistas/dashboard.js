$(document).ready(function () {
    console.log("✅ Dashboard cargado");

    // ============================================
    // 1. CARGAR RESUMEN (TOTALES)
    // ============================================
    function cargarResumen() {
        $.ajax({
            url: "/DashBoard/ObtenerResumen",
            type: "GET",
            success: function (data) {
                console.log("Resumen cargado:", data);

                // Actualizar tarjetas
                $("#totalVenta").text(data.totalVentas);
                $("#totalIngresos").text("$" + data.totalIngresos.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }));
                $("#totalProductos").text(data.totalProductos);
                $("#totalCategorias").text(data.totalCategorias);
            },
            error: function () {
                console.warn("Error cargando resumen");
            }
        });
    }

    // ============================================
    // 2. CARGAR GRÁFICO DE VENTAS (ÚLTIMOS 7 DÍAS)
    // ============================================
    function cargarGraficoVentas() {
        $.ajax({
            url: "/DashBoard/ObtenerVentasUltimos7Dias",
            type: "GET",
            success: function (data) {
                console.log("Datos ventas 7 días:", data);
                crearGraficoVentas(data);
            },
            error: function () {
                console.warn("Error cargando ventas 7 días");
            }
        });
    }

    function crearGraficoVentas(datos) {
        const ctx = document.getElementById('charVentas').getContext('2d');

        // Destruir gráfico anterior si existe
        if (window.ventasChart) {
            window.ventasChart.destroy();
        }

        const fechas = datos.map(d => d.fecha);
        const totales = datos.map(d => d.total);
        const cantidades = datos.map(d => d.cantidad);

        window.ventasChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: fechas,
                datasets: [{
                    label: 'Monto ($)',
                    data: totales,
                    borderColor: '#4e73df',
                    backgroundColor: 'rgba(78, 115, 223, 0.05)',
                    borderWidth: 2,
                    fill: true,
                    tension: 0.4
                }, {
                    label: 'Cantidad de Ventas',
                    data: cantidades,
                    borderColor: '#1cc88a',
                    backgroundColor: 'rgba(28, 200, 138, 0.05)',
                    borderWidth: 2,
                    fill: true,
                    tension: 0.4
                }]
            },
            options: {
                maintainAspectRatio: false,
                responsive: true,
                plugins: {
                    legend: {
                        display: true,
                        position: 'top'
                    },
                    tooltip: {
                        mode: 'index',
                        intersect: false
                    }
                },
                scales: {
                    x: {
                        grid: {
                            display: false
                        }
                    },
                    y: {
                        beginAtZero: true,
                        grid: {
                            borderDash: [2],
                            drawBorder: false
                        },
                        ticks: {
                            callback: function (value) {
                                return '$' + value.toLocaleString();
                            }
                        }
                    }
                }
            }
        });
    }

    // ============================================
    // 3. CARGAR GRÁFICO DE PRODUCTOS MÁS VENDIDOS
    // ============================================
    function cargarGraficoProductos() {
        $.ajax({
            url: "/DashBoard/ObtenerProductosMasVendidos",
            type: "GET",
            success: function (data) {
                console.log("Productos más vendidos:", data);
                crearGraficoProductos(data);
            },
            error: function () {
                console.warn("Error cargando productos más vendidos");
            }
        });
    }

    function crearGraficoProductos(datos) {
        const ctx = document.getElementById('charProductos').getContext('2d');

        // Destruir gráfico anterior si existe
        if (window.productosChart) {
            window.productosChart.destroy();
        }

        const nombres = datos.map(d => d.nombreProducto || `Producto ${d.productoId}`);
        const cantidades = datos.map(d => d.cantidadVendida);

        // Colores para el gráfico
        const colores = [
            '#4e73df', '#1cc88a', '#36b9cc', '#f6c23e', '#e74a3b',
            '#858796', '#6f42c1', '#20c9a6', '#fd7e14', '#e83e8c'
        ];

        window.productosChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: nombres,
                datasets: [{
                    data: cantidades,
                    backgroundColor: colores.slice(0, datos.length),
                    hoverBackgroundColor: colores.slice(0, datos.length),
                    hoverBorderColor: "rgba(234, 236, 244, 1)",
                }]
            },
            options: {
                maintainAspectRatio: false,
                responsive: true,
                plugins: {
                    legend: {
                        display: true,
                        position: 'right',
                        labels: {
                            boxWidth: 15,
                            padding: 20
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                const label = context.label || '';
                                const value = context.raw || 0;
                                const total = context.dataset.data.reduce((a, b) => a + b, 0);
                                const percentage = Math.round((value / total) * 100);
                                return `${label}: ${value} unidades (${percentage}%)`;
                            }
                        }
                    }
                }
            }
        });
    }

    // ============================================
    // 4. CARGAR TODO AL INICIAR
    // ============================================
    function inicializarDashboard() {
        cargarResumen();
        cargarGraficoVentas();
        cargarGraficoProductos();

        // Refrescar cada 60 segundos
        setInterval(function () {
            cargarResumen();
            cargarGraficoVentas();
            cargarGraficoProductos();
        }, 60000);
    }

    // Iniciar
    inicializarDashboard();
});