using ControladorNegocio.Tabla;
using Entidades.Tabla;
using System.Data;
using System.Web.Http;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using HttpPutAttribute = System.Web.Http.HttpPutAttribute;

namespace ServiciosApi.Controllers.Tabla
{
    public class TAVeterinarioController : ApiController
    {
        [HttpPost]
        [ActionName("Insertar")]
        public DataTable Insertar(TAVeterinario objeto)
        {
            var controlador = new ctrTAVeterinario();
            var respuesta = controlador.Insertar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Obtener")]
        public DataTable Obtener(TAVeterinario objeto)
        {
            var controlador = new ctrTAVeterinario();
            var respuesta = controlador.Obtener(objeto);
            return respuesta;
        }
        [HttpPut]
        [ActionName("Actualizar")]
        public bool Actualizar(TAVeterinario objeto)
        {
            var controlador = new ctrTAVeterinario();
            var respuesta = controlador.Actualizar(objeto);
            return respuesta;
        }
        [HttpPost]
        [ActionName("Eliminar")]
        public bool Eliminar(TAVeterinario objeto)
        {
            var controlador = new ctrTAVeterinario();
            var respuesta = controlador.Eliminar(objeto);
            return respuesta;
        }
    }
}
