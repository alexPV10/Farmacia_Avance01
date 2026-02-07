$(document).ready(function () {
    $("#btnBuscar").click(function () {
        const fechaInicio = $("#txtFechaInicio").val();
        const fechaFin = $("#txtFechaFin").val();

        if (fechaInicio === "" || fechaFin === "") {
            alert("Debe ingresar fechas");
            return;
        }

        $("#tbhistorial").DataTable({
            destroy: true,
            responsive: true,
            ajax: {
                url: `/Venta/Historial?fechaInicio=${fechaInicio}&fechaFin=${fechaFin}`,
                type: "GET",
                datatype: "json"
            },
            columns: [
                { data: "fechaHoraVenta" },
                { data: "idVenta" }, // O Número correlativo
                { data: "idFormPagoNavigation.nombreFormaPago" },
                { data: "cliente" },
                { data: "totalVenta", render: d => `$${parseFloat(d).toFixed(2)}` },
                {
                    defaultContent: '<button class="btn btn-info btn-sm btn-ver-detalle"><i class="fas fa-eye"></i> Ver Detalle</button>',
                    orderable: false
                }
            ],
            language: { url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json" }
        });
    });
});