using System;
using System.Data.SqlClient;
using System.Data;
using Entidades.Tabla;

namespace ControladorNegocio.Tabla
{
    public class ctrTAMascota
    {

        private string cadenaConexion = "Data Source=DESKTOP-SLR8DN3\\SQLEXPRESS;Initial Catalog=EJERCICIO3;Integrated Security=True";

        public DataTable Insertar(TAMascota objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand agregar = new SqlCommand("PRCTAMascota", conexion))
                {
                    agregar.CommandType = CommandType.StoredProcedure;

                    agregar.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);
                    agregar.Parameters.AddWithValue("@DueñoId", objeto.DueñoId);
                    agregar.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                    agregar.Parameters.AddWithValue("@Raza", objeto.Raza);
                    agregar.Parameters.AddWithValue("@Edad", objeto.Edad);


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
        public DataTable Obtener(TAMascota objeto)
        {
            DataTable datos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand obtener = new SqlCommand("PRRTAMascota", conexion))
                {
                    obtener.CommandType = CommandType.StoredProcedure;
                    obtener.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);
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
        public bool Actualizar(TAMascota objeto)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand actualizar = new SqlCommand("PRUTAMascota", conexion))
                    {
                        actualizar.CommandType = CommandType.StoredProcedure;

                        actualizar.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);
                        actualizar.Parameters.AddWithValue("@EspecieId", objeto.EspecieId);
                        actualizar.Parameters.AddWithValue("@DueñoId", objeto.DueñoId);
                        actualizar.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                        actualizar.Parameters.AddWithValue("@Raza", objeto.Raza);
                        actualizar.Parameters.AddWithValue("@Edad", objeto.Edad);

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
        public bool Eliminar(TAMascota objeto)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                using (SqlCommand eliminar = new SqlCommand("PRDTAMascota", conexion))
                {
                    eliminar.CommandType = CommandType.StoredProcedure;

                    eliminar.Parameters.AddWithValue("@MascotaId", objeto.MascotaId);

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
