using Entidades.Tabla;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ControladorNegocio.Tabla
{
    public class ctrTAConsulta
    {
        private string cadenaConexion = "Data Source=DESKTOP-EFTCLHO;Initial Catalog=EJERCICIO3;Integrated Security=True";
   
        public DataTable Insertar(TAConsulta objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTAConsulta", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);
                    agregar.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);
                    agregar.Parameters.AddWithValue("@Fecha", objeto.Fecha);
                    agregar.Parameters.AddWithValue("@Diagnostico", objeto.Diagnostico);
                    agregar.Parameters.AddWithValue("@Tratamiento", objeto.Tratamiento);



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
        public DataTable Obtener(TAConsulta objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTAConsulta", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@ConsultaId", objeto.ConsultaId);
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
        public bool Actualizar(TAConsulta objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTAConsulta", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@ConsultaId", objeto.ConsultaId);
                        actualizar.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);
                        actualizar.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);
                        actualizar.Parameters.AddWithValue("@Fecha", objeto.Fecha);
                        actualizar.Parameters.AddWithValue("@Diagnostico", objeto.Diagnostico);
                        actualizar.Parameters.AddWithValue("@Tratamiento", objeto.Tratamiento);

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
        public bool Eliminar(TAConsulta objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTAConsulta", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@ConsultaId", objeto.ConsultaId);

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