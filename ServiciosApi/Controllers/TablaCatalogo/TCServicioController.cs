using ControladorNegocio.TablaCatalogo;
using Entidades.TablaCatalogo;
using System.Data;
using System.Web.Http;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;

namespace ServiciosApi.Controllers.Tabla
{
    public class TCServicioController : ApiController
    {
        [HttpPost]
        [ActionName("Insertar")]
        public DataTable Insertar(TCServicio objeto)
        {
            var controlador = new ctrTCServicio();
            var respuesta = controlador.Insertar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obtener")]
        public DataTable Obtener(TCServicio objeto)
        {
            var controlador = new ctrTCServicio();
            var respuesta = controlador.Obtener(objeto);
            return respuesta;
        }
        [HttpPut]
        [ActionName("Actualizar")]
        public bool Actualizar(TCServicio objeto)
        {
            var controlador = new ctrTCServicio();
            var respuesta = controlador.Actualizar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Eliminar")]
        public bool Eliminar(TCServicio objeto)
        {
            var controlador = new ctrTCServicio();
            var respuesta = controlador.Eliminar(objeto);
            return respuesta;
        }
    }
}
