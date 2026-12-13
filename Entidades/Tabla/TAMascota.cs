namespace Entidades.Tabla
{
    public class TAMascota
    {
        public int MascotaId { get; set; }
        public int EspecieId { get;  set; }
        public int DueñoId { get; set; }
        public string Nombre { get;  set; }
        public string Especie { get;  set; }
        public string DueñoNombre { get;  set; }
        public string Raza { get; set; }
        public int Edad { get; set; }
        public int Estatus { get; set;}
    }
}
