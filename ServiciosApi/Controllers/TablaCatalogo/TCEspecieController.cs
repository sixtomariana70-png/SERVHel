using ControladorNegocio.TablaCatalogo;
using Entidades.TablaCatalogo;
using System.Data;
using System.Web.Http;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;

namespace ServiciosApi.Controllers.Tabla
{
    public class TCEspecieController : ApiController
    {
        [HttpPost]
        [ActionName("Insertar")]
        public DataTable Insertar(TCEspecie objeto)
        {
            var controlador = new ctrTCEspecie();
            var respuesta = controlador.Insertar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obtener")]
        public DataTable Obtener(TCEspecie objeto)
        {
            var controlador = new ctrTCEspecie();
            var respuesta = controlador.Obtener(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obten")]
        public DataTable Obten(TCEspecie objeto)
        {
            var controlador = new ctrTCEspecie();
            var respuesta = controlador.Obten(objeto);
            return respuesta;
        }
        [HttpPut]
        [ActionName("Actualizar")]
        public bool Actualizar(TCEspecie objeto)
        {
            var controlador = new ctrTCEspecie();
            var respuesta = controlador.Actualizar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Eliminar")]
        public bool Eliminar(TCEspecie objeto)
        {
            var controlador = new ctrTCEspecie();
            var respuesta = controlador.Eliminar(objeto);
            return respuesta;
        }
    }
}
