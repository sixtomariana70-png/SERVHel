using ControladorNegocio.Tabla;
using Entidades.Tabla;
using System.Data;
using System.Web.Http;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;

namespace ServiciosApi.Controllers.Tabla
{
    public class TAMascotaController : ApiController
    {
        [HttpPost]
        [ActionName("Insertar")]
        public DataTable Insertar(TAMascota objeto)
        {
            var controlador = new ctrTAMascota();
            var respuesta = controlador.Insertar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obtener")]
        public DataTable Obtener(TAMascota objeto)
        {
            var controlador = new ctrTAMascota();
            var respuesta = controlador.Obtener(objeto);
            return respuesta;
        }
        [HttpPut]
        [ActionName("Actualizar")]
        public bool Actualizar(TAMascota objeto)
        {
            var controlador = new ctrTAMascota();
            var respuesta = controlador.Actualizar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Eliminar")]
        public bool Eliminar(TAMascota objeto)
        {
            var controlador = new ctrTAMascota();
            var respuesta = controlador.Eliminar(objeto);
            return respuesta;
        }
    }
}
