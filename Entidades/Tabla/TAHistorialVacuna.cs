using System;

namespace Entidades.Tabla
{
    public class TAHistorialVacuna
    {
        public string HistorialVacunaId { get; set; }
        public int MascotaId { get; set; }
        public string NombreVacuna { get; set; }
        public DateTime FechaVacunacion { get; set; }
        public int Estatus { get; set; }
    }
}
