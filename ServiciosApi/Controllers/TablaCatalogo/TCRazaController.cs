using ControladorNegocio.TablaCatalogo;
using Entidades.TablaCatalogo;
using System.Data;
using System.Web.Http;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;

namespace ServiciosApi.Controllers.Tabla
{
    public class TCRazaController : ApiController
    {
        [HttpPost]
        [ActionName("Insertar")]
        public DataTable Insertar(TCRaza objeto)
        {
            var controlador = new ctrTCRaza();
            var respuesta = controlador.Insertar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obtener")]
        public DataTable Obtener(TCRaza objeto)
        {
            var controlador = new ctrTCRaza();
            var respuesta = controlador.Obtener(objeto);
            return respuesta;
        }
        [HttpPut]
        [ActionName("Actualizar")]
        public bool Actualizar(TCRaza objeto)
        {
            var controlador = new ctrTCRaza();
            var respuesta = controlador.Actualizar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Eliminar")]
        public bool Eliminar(TCRaza objeto)
        {
            var controlador = new ctrTCRaza();
            var respuesta = controlador.Eliminar(objeto);
            return respuesta;
        }
    }
}
