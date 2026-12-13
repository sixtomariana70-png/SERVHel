using Entidades.Tabla;
using System;
using System.Data.SqlClient;
using System.Data;
using Entidades.TablaCatalogo;

namespace ControladorNegocio.Tabla
{
    public class ctrTADueño
    {
        private string cadenaConexion = "Data Source=DESKTOP-SLR8DN3\\SQLEXPRESS;Initial Catalog=EJERCICIO3;Integrated Security=True";

        public DataTable Insertar(TADueño objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTADueño", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@PrimerNombre", objeto.PrimerNombre);
                    agregar.Parameters.AddWithValue("@SegundoNombre", objeto.SegundoNombre);
                    agregar.Parameters.AddWithValue("@ApellidoPaterno", objeto.ApellidoPaterno);
                    agregar.Parameters.AddWithValue("@ApellidoMaterno", objeto.ApellidoMaterno);
                    agregar.Parameters.AddWithValue("@Telefono", objeto.Telefono);
                    agregar.Parameters.AddWithValue("@Direccion", objeto.Direccion);
                    agregar.Parameters.AddWithValue("@Correo", objeto.Correo);


                    try
                    {
                        conexion.Open();
                        SqlDataAdapter adaptadorSql = new SqlDataAdapter(agregar);
                        adaptadorSql.Fill(datos);
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }
            return datos;
        }
        public DataTable Obtener(TADueño objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTADueño", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@DueñoId", objeto.DueñoId);
                    obtener.Parameters.AddWithValue("@Estatus", objeto.Estatus);

                    try
                    {
                        conexion.Open();
                        SqlDataAdapter adaptadorSql = new SqlDataAdapter(obtener);
                        adaptadorSql.Fill(datos);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }

            return datos;
        }
        public bool Actualizar(TADueño objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTADueño", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@DueñoId", objeto.DueñoId);
                        actualizar.Parameters.AddWithValue("@PrimerNombre", objeto.PrimerNombre);
                        actualizar.Parameters.AddWithValue("@SegundoNombre", objeto.SegundoNombre);
                        actualizar.Parameters.AddWithValue("@ApellidoPaterno", objeto.ApellidoPaterno);
                        actualizar.Parameters.AddWithValue("@ApellidoMaterno", objeto.ApellidoMaterno);
                        actualizar.Parameters.AddWithValue("@Telefono", objeto.Telefono);
                        actualizar.Parameters.AddWithValue("@Direccion", objeto.Direccion);
                        actualizar.Parameters.AddWithValue("@Correo", objeto.Correo);

                        conexion.Open();
                        actualizar.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool Eliminar(TADueño objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTADueño", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@DueñoId", objeto.DueñoId);

                    try
                    {
                        conexion.Open();
                        eliminar.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
        }
    }
}