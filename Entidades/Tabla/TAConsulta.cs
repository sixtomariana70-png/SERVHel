using System;

namespace Entidades.Tabla
{
    public class TAConsulta
    {
        public int ConsultaId { get; set; }
        public int MascotaId { get; set; }
        public int VeterinarioId { get;set; }
        public DateTime Fecha { get;  set; }
        public string Diagnostico { get; set;}
        public string Tratamiento { get; set;}
        public int Estatus { get; set;}
    }
}
