using System;

namespace Entidades.Tabla
{
    public class TACita
    {
        public int CitaId { get; set; } 
        public int MascotaId { get; set; }
        public int VeterinarioId { get; set;}
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; }
        public int Estatus { get; set; }
    }
    
}
