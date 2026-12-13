using System;
using System.Data.SqlClient;
using System.Data;
using Entidades;
using Entidades.TablaCatalogo;

namespace ControladorNegocio.TablaCatalogo
{
    public class ctrTCEspecie
    {
        private string cadenaConexion =
            "Data Source=DESKTOP-SLR8DN3\\SQLEXPRESS;Initial Catalog=EJERCICIO3;Integrated Security=True";

        public DataTable Insertar(TCEspecie objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTCEspecie", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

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

        public DataTable Obtener(TCEspecie objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTCEspecie", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);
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

        public DataTable Obten(TCEspecie objeto)
        {
            DataTable datos = new DataTable();
            using (SqlConnection conexion = new SqlConnection(Conexion.rutaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTCEspecie", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);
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

        public bool Actualizar(TCEspecie objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTCEspecie", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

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
        public bool Eliminar(TCEspecie objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTCEspecie", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);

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
