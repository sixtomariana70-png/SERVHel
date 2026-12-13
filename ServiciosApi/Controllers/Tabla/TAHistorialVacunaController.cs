using ControladorNegocio.Tabla;
using Entidades.Tabla;
using System.Data;
using System.Web.Http;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;

namespace ServiciosApi.Controllers.Tabla
{
    public class TAHistorialVacunaController : ApiController
    {
        [HttpPost]
        [ActionName("Insertar")]
        public DataTable Insertar(TAHistorialVacuna objeto)
        {
            var controlador = new ctrTAHistorialVacuna();
            var respuesta = controlador.Insertar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obtener")]
        public DataTable Obtener(TAHistorialVacuna objeto)
        {
            var controlador = new ctrTAHistorialVacuna();
            var respuesta = controlador.Obtener(objeto);
            return respuesta;
        }
        [HttpPut]
        [ActionName("Actualizar")]
        public bool Actualizar(TAHistorialVacuna objeto)
        {
            var controlador = new ctrTAHistorialVacuna();
            var respuesta = controlador.Actualizar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Eliminar")]
        public bool Eliminar(TAHistorialVacuna objeto)
        {
            var controlador = new ctrTAHistorialVacuna();
            var respuesta = controlador.Eliminar(objeto);
            return respuesta;
        }
    }
}
