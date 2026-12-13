using Entidades.Tabla;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ControladorNegocio.Tabla
{
    public class ctrTACita
    {
        private string cadenaConexion = "Data Source=DESKTOP-EFTCLHO;Initial Catalog=EJERCICIO3;Integrated Security=True";
       
        public DataTable Insertar(TACita objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTACita", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);
                    agregar.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);
                    agregar.Parameters.AddWithValue("@Fecha", objeto.Fecha);
                    agregar.Parameters.AddWithValue("@Motivo", objeto.Motivo);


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
        public DataTable Obtener(TACita objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTACita", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@CitaId", objeto.CitaId);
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
        public bool Actualizar(TACita objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTACita", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@CitaId", objeto.CitaId);
                        actualizar.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);
                        actualizar.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);
                        actualizar.Parameters.AddWithValue("@Fecha", objeto.Fecha);
                        actualizar.Parameters.AddWithValue("@Motivo", objeto.Motivo);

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
        public bool Eliminar(TACita objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTACita", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@CitaId", objeto.CitaId);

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