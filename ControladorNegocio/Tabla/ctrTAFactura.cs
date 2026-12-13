using Entidades.Tabla;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ControladorNegocio.Tabla
{
    public class ctrTAFactura
    {
        private string cadenaConexion = "Data Source=DESKTOP-EFTCLHO;Initial Catalog=EJERCICIO3;Integrated Security=True";
    
        public DataTable Insertar(TAFactura objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTAFactura", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@ConsultaId", objeto.ConsultaId);
                    agregar.Parameters.AddWithValue("@ServicioId", objeto.ServicioId);
                    agregar.Parameters.AddWithValue("@Total", objeto.Total);
                    agregar.Parameters.AddWithValue("@Fecha", objeto.Fecha);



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
        public DataTable Obtener(TAFactura objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTAFactura", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@FacturaId", objeto.FacturaId);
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
        public bool Actualizar(TAFactura objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTAFactura", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@FacturaId", objeto.FacturaId);
                        actualizar.Parameters.AddWithValue("@ConsultaId", objeto.ConsultaId);
                        actualizar.Parameters.AddWithValue("@ServicioId", objeto.ServicioId);
                        actualizar.Parameters.AddWithValue("@Total", objeto.Total);
                        actualizar.Parameters.AddWithValue("@Fecha", objeto.Fecha);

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
        public bool Eliminar(TAFactura objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTAFactura", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@FacturaId", objeto.FacturaId);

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
