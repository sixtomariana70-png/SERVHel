using Entidades.TablaCatalogo;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ControladorNegocio.TablaCatalogo
{
    public class ctrTCRaza
    {
        private string cadenaConexion = "Data Source=DESKTOP-EFTCLHO;Initial Catalog=EJERCICIO3;Integrated Security=True";
        public DataTable Insertar(TCRaza objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTCRaza", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);
                    agregar.Parameters.AddWithValue("@Nombre", objeto.Nombre);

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

        public DataTable Obtener(TCRaza objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTCRaza", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@RazaId", objeto.RazaId);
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
        public bool Actualizar(TCRaza objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTCRaza", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@RazaId", objeto.RazaId);
                        actualizar.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);
                        actualizar.Parameters.AddWithValue("@Nombre", objeto.Nombre);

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
        public bool Eliminar(TCRaza objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTCRaza", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@RazaId", objeto.RazaId);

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
