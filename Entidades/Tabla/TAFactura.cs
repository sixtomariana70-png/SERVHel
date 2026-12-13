using System;

namespace Entidades.Tabla
{
    public class TAFactura
    {
        public int FacturaId { get; set; }
        public int ConsultaId { get; set; }
        public int ServicioId { get; set; }
        public string Total { get; set;}
        public DateTime Fecha { get; set; }
        public int Estatus { get; set; }
    }
}
