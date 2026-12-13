using Entidades.Tabla;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ControladorNegocio.Tabla
{
    public class ctrTAVeterinario
    {
        private string cadenaConexion = "Data Source=DESKTOP-EFTCLHO;Initial Catalog=EJERCICIO3;Integrated Security=True";
        public DataTable Insertar(TAVeterinario objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTAVeterinario", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@PrimerNombre", objeto.PrimerNombre);
                    agregar.Parameters.AddWithValue("@SegundoNombre", objeto.SegundoNombre);
                    agregar.Parameters.AddWithValue("@ApellidoPaterno", objeto.ApellidoPaterno);
                    agregar.Parameters.AddWithValue("@ApellidoMaterno", objeto.ApellidoMaterno);
                    agregar.Parameters.AddWithValue("@Telefono", objeto.Telefono);
                    agregar.Parameters.AddWithValue("@Especialidad", objeto.Especialidad);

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
        public DataTable Obtener(TAVeterinario objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTAVeterinario", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);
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
        public bool Actualizar(TAVeterinario objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTAVeterinario", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);
                        actualizar.Parameters.AddWithValue("@PrimerNombre", objeto.PrimerNombre);
                        actualizar.Parameters.AddWithValue("@SegundoNombre", objeto.SegundoNombre);
                        actualizar.Parameters.AddWithValue("@ApellidoPaterno", objeto.ApellidoPaterno);
                        actualizar.Parameters.AddWithValue("@ApellidoMaterno", objeto.ApellidoMaterno);
                        actualizar.Parameters.AddWithValue("@Telefono", objeto.Telefono);
                        actualizar.Parameters.AddWithValue("@Especialidad", objeto.Especialidad);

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
        public bool Eliminar(TAVeterinario objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTAVeterinario", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@VeterinarioId", objeto.VeterinarioId);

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
