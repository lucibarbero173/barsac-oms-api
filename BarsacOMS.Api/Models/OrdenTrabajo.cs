namespace BarsacOMS.Api.Models
{
    public class OrdenTrabajo
    {
        public int Id { get; set; }

        // Relación
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        // Snapshot
        public string NombreCliente { get; set; }

        public string Telefono { get; set; }

        public string Solicitante { get; set; }

        public string Disciplina { get; set; }

        public string ListaPrecios { get; set; }

        // Fechas
        public DateTime FechaPedido { get; set; }

        public DateTime FechaEntrega { get; set; }

        // Estado
        public EstadoOrden Estado { get; set; }

        public string FormaPago { get; set; } = "efectivo";

        // Totales
        // Lo que el cliente tiene que pagar (lo usan el saldo, Estadísticas, etc.):
        // ImporteTotal = Subtotal (suma de los renglones) - Descuento + Iva.
        public decimal ImporteTotal { get; set; }

        // Descuento sobre el pedido (en $). No es un cobro: no pasa por ninguna cuenta.
        public decimal Descuento { get; set; }

        // Pedidos que se facturan con IVA: alícuota (0 = sin IVA, 21, 10.5) y el monto que se
        // suma, calculado sobre el subtotal menos el descuento.
        public decimal IvaPorcentaje { get; set; }
        public decimal Iva { get; set; }

        public decimal? Senas { get; set; }

        public decimal? OtrosCobros { get; set; }

        public decimal Saldo { get; set; }


        // Detalle
        public List<DetallePedido> Detalles { get; set; } = new();
    }
}