using Entidades.Tabla;
using Entidades.TablaCatalogo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.UI.WebControls;
using ControladorNegocio.Tabla;
using ControladorNegocio.TablaCatalogo;

namespace Vistas.Vistas
{
    public partial class RegistroMascotas : System.Web.UI.Page
    {
        private string Id;
        private ctrTCEspecie controladorEspeciee = new ctrTCEspecie();
        private ctrTAMascota controladorMascota = new ctrTAMascota();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    //CargarEspeciee();
                    CargarMascotas();
                    CargarDueño();
                }
                catch (Exception ex)
                {

                }
            }
        }

        //protected void CargarEspeciee()
        //{
        //    var especie = controladorEspeciee.Obten(new TCEspecie { Estatus = 1 });
        //    ddlEspecie.DataTextField = "Nombre";
        //    ddlEspecie.DataValueField = "EspecieId";
        //    ddlEspecie.DataSource = especie;
        //    ddlEspecie.DataBind();
        //}
        //protected async void CargarEspecie()
        //{
        //    var peticion = "https://localhost:44340/api/TCEspecie/Obtener";
        //    var objeto = new TCEspecie() { Estatus = 1 };

        //    using (HttpClient cliente = new HttpClient())
        //    {
        //        var json = JsonConvert.SerializeObject(objeto);
        //        var contentido = new StringContent(json, Encoding.UTF8, "application/json");

        //        HttpResponseMessage respuesta = await cliente.PostAsync(peticion, contentido);

        //        var respuestaJson = await respuesta.Content.ReadAsStringAsync();
        //        var especies = JsonConvert.DeserializeObject<List<TCEspecie>>(respuestaJson);

        //        ddlEspecie.DataTextField = "Nombre";
        //        ddlEspecie.DataValueField = "EspecieId";
        //        ddlEspecie.DataSource = especies;
        //        ddlEspecie.DataBind();
        //    }
        //}
        public bool ValidaCurp(string curp)
        {
            if (curp != "" && curp.Length == 18)
            {
                string diccionario = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
                int suma = 0, caracter = -1;
                string expresion = @"[A-Z]"
                                + "[A,E,I,O,U,X]"
                                + "[A-Z]{2}"
                                + "[0-9]{2}[0-1][0-9][0-3][0-9]"
                                + "[M,H,X]"
                                + "(AS|B[C,S]|C[C,L,M,S,H]|D[F,G]|G[T,R]|HG|JC|M[C,N,S]|N[E,T,L]|OC|PL|Q[T,R]|S[P,L,R]|T[C,S,L]|VZ|YN|ZS)"
                                + "[B,C,D,F,G,H,J,K,L,M,N,Ñ,P,Q,R,S,T,V,W,X,Y,Z]{3}"
                                + "[0-9,A-Z]";

                string curp17 = curp.Substring(0, 17).ToUpper();
                int digito = Convert.ToInt16(curp.Substring(17, 1));

                System.Text.RegularExpressions.Regex automata = new System.Text.RegularExpressions.Regex(expresion);

                if (automata.IsMatch(curp17))
                {
                    for (int recorrido = 0; recorrido < curp17.Length; recorrido++)
                    {
                        suma += Convert.ToInt16(diccionario.IndexOf(curp17.Substring(recorrido, 1))) * (18 - recorrido);
                    }
                    caracter = 10 - (suma % 10);
                    if (caracter == 10) caracter = 0;
                }

                return digito == caracter;
            }
            else
            {
                return false;
            }
        }

        protected async void CargarDueño()
        {
            var peticion = "https://localhost:44340/api/TADueño/Obtener";
            var objeto = new TADueño() { Estatus = 1 };
            using (HttpClient cliente = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(objeto);
                var contentido = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync(peticion, contentido);

                var respuestaJson = await respuesta.Content.ReadAsStringAsync();
                var dueño = JsonConvert.DeserializeObject<List<TADueño>>(respuestaJson);

                ddlDueño.DataTextField = "DueñoNombre";
                ddlDueño.DataValueField = "DueñoId";
                ddlDueño.DataSource = dueño;
                ddlDueño.DataBind();
            }
        }
        protected async void CargarMascotas()
        {
            var peticion = "https://localhost:44340/api/TAMascota/Obtener";
            var objeto = new TAMascota() { Estatus = 1 };

            using (HttpClient cliente = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(objeto);
                var contentido = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync(peticion, contentido);

                if (respuesta.IsSuccessStatusCode)
                {
                    var respuestaJson = await respuesta.Content.ReadAsStringAsync();
                    var mascota = JsonConvert.DeserializeObject<List<TAMascota>>(respuestaJson);
                    rptMascotasModal.DataSource = mascota;
                    rptMascotasModal.DataBind();
                }
            }
        }
        //protected void LimpiarFormulario()
        //{
        //    txtNombre.Text = string.Empty;
        //    txtRaza.Text = string.Empty;
        //    txtEdad.Text = string.Empty;
        //    ddlEspecie.SelectedIndex = 0;
        //    ddlDueño.SelectedIndex = 0;
        //}

        //protected void registrar()
        //{
        //    var objMascota = new TAMascota()
        //    {
        //        EspecieId = Convert.ToInt32((ddlEspecie.SelectedValue)),
        //        DueñoId = Convert.ToInt32(ddlDueño.SelectedValue),
        //        Nombre = txtNombre.Text,
        //        Raza = txtRaza.Text,
        //        Edad = Convert.ToInt32(txtEdad.Text)
        //    };
        //    var respuesta = controladorMascota.Insertar(objMascota);
        //    lblMensaje.Text = "<script>alert('Mascota registrada correctamente');</script>";
        //    LimpiarFormulario();
        //}
        //protected async void btnRegistrar_Onclick(object sender, EventArgs e)
        //{
        //    var peticion = "https://localhost:44340/api/TAMascota/Insertar";
        //    var objeto = new TAMascota()
        //    {
        //        EspecieId = Convert.ToInt32(ddlEspecie.SelectedValue),
        //        DueñoId = Convert.ToInt32(ddlDueño.SelectedValue),
        //        Nombre = txtNombre.Text,
        //        Raza = txtRaza.Text,
        //        Edad = Convert.ToInt32(txtEdad.Text),
        //    };
        //    using (HttpClient cliente = new HttpClient())
        //    {
        //        var json = JsonConvert.SerializeObject(objeto);
        //        var contentido = new StringContent(json, Encoding.UTF8, "application/json");

        //        HttpResponseMessage respuesta = await cliente.PostAsync(peticion, contentido);

        //        if (respuesta.IsSuccessStatusCode)
        //        {
        //            lblMensaje.Text = "<script>alert('Mascota registrada correctamente');</script>";
        //            LimpiarFormulario();
        //        }
        //        else
        //        {
        //            lblMensaje.Text = "<script>alert('Error al Registrar a la Mascota');</script>";
        //        }
        //    }

        //    registrar();

        //}
        //protected async void btnActualizar_OnClick(object sender, EventArgs e)
        //{

        //    var mascotaId = Session["MascotaIdSeleccionada"].ToString();

        //    CheckBox chkBox = rptMascotasModal.Items.Cast<RepeaterItem>()
        //        .Select(item => item.FindControl("chkMascota") as CheckBox)
        //        .FirstOrDefault(item => item.Attributes["data-mascotaid"] == mascotaId);

        //    if (chkBox != null && chkBox.Checked)
        //    {
        //        var peticion = $"https://localhost:44340/api/TAMascota/Actualizar/{mascotaId}";
        //        var objeto = new TAMascota()
        //        {
        //            MascotaId = Convert.ToInt32(mascotaId),
        //            EspecieId = Convert.ToInt32(ddlEspecie.SelectedValue),
        //            DueñoId = Convert.ToInt32(ddlDueño.SelectedValue),
        //            Nombre = txtNombre.Text,
        //            Raza = txtRaza.Text,
        //            Edad = Convert.ToInt32(txtEdad.Text),
        //        };

        //        using (HttpClient cliente = new HttpClient())
        //        {
        //            var json = JsonConvert.SerializeObject(objeto);
        //            var contentido = new StringContent(json, Encoding.UTF8, "application/json");

        //            HttpResponseMessage respuesta = await cliente.PutAsync(peticion, contentido);

        //            if (respuesta.IsSuccessStatusCode)
        //            {
        //                lblMensaje.Text = "<script>alert('Mascota actualizada correctamente');</script>";
        //                Response.Redirect(Request.RawUrl);
        //            }
        //            else
        //            {
        //                lblMensaje.Text = "<script>alert('Error al actualizar la Mascota');</script>";
        //            }

        //        }
        //    }
        //}
        protected void chkMascota_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkBox = (CheckBox)sender;
            if (chkBox.Checked)
            {
                Id = chkBox.Attributes["data-mascotaid"];
                Session["MascotaIdSeleccionada"] = Id;
            }
        }

        protected async void btnEditar_OnClick(object sender, EventArgs e)
        {
            var peticion = "https://localhost:44340/api/TAMascota/Obtener";

            var objeto = new TAMascota() { MascotaId = Convert.ToInt32(Id), Estatus = 1 };

            using (HttpClient cliente = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(objeto);
                var contentido = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync(peticion, contentido);

                if (respuesta.IsSuccessStatusCode)
                {
                    var respuestaJson = await respuesta.Content.ReadAsStringAsync();
                    var mascota = JsonConvert.DeserializeObject<List<TAMascota>>(respuestaJson);

                    if (mascota.Count > 0)
                    {
                        TAMascota objetoMascota = mascota[0];

                        txtNombre.Text = objetoMascota.Nombre;
                        ddlDueño.SelectedValue = objetoMascota.DueñoId.ToString();
                        txtRaza.Text = objetoMascota.Raza;
                    }
                }
            }
            lblEditar.Text = "Editar Mascota";
            btnRegistrar.Visible = false;
            btnActualizar.Visible = true;
            btnCancelar.Visible = true;
        }

        protected void btnCancelar_OnClick(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }

        protected async void btnEliminar_OnClick(object sender, EventArgs e)
        {
            var peticion = "https://localhost:44340/api/TAMascota/Eliminar";
            var objeto = new TAMascota() { MascotaId = Convert.ToInt32(Id) };

            using (HttpClient cliente = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(objeto);
                var contentido = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync(peticion, contentido);
                if (respuesta.IsSuccessStatusCode)
                {
                    var respuestaJson = await respuesta.Content.ReadAsStringAsync();
                    lblMensaje.Text = "<script>alert('Mascota eliminada correctamente');</script>";
                    Response.Redirect(Request.RawUrl);
                }
                else
                {
                    lblMensaje.Text = "<script>alert('Error al actualizar la Mascota');</script>";
                }
            }
        }
    }
}