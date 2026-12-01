using BarsacOMS.Api.Models;

namespace BarsacOMS.Api.DTOs
{
    public class CrearOrdenDTO
    {
        public int ClienteId { get; set; }

        public DateTime FechaPedido { get; set; }
        public DateTime FechaEntrega { get; set; }

        // Al editar: null = no se tocó en el formulario, queda el estado que ya tiene el pedido
        public EstadoOrden? Estado { get; set; }

        public string FormaPago { get; set; } = "efectivo";

        // Descuento en $ sobre la suma de los renglones. Al editar, null = dejar el que tenía.
        public decimal? Descuento { get; set; }

        // Alícuota de IVA (0 = sin IVA). Al editar, null = dejar la que tenía.
        public decimal? IvaPorcentaje { get; set; }

        public List<CrearDetalleDTO> Detalles { get; set; }
    }
}
