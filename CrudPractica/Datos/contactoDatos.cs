using CrudPractica.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CrudPractica.Datos
{
    public class contactoDatos
    {
        //este metodo me lista todos los registros de la tabla contactos 
         public List<contactoModel> listar()
        {
            var oLista = new List<contactoModel>();

            var con = new Conexion();
            
            using (var conexion = new SqlConnection(con.getCadenaSQL()))
            {
                conexion.Open();

                SqlCommand cmd = new SqlCommand("ps_listar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                         oLista.Add(new contactoModel()
                        {
                            id = Convert.ToInt32(dr["con_id"]),
                            nombre = dr["con_nombre"].ToString(),
                            telefono = dr["con_telefono"].ToString(),
                            correo = dr["con_correo"].ToString()
                        });
                    }
                }
            }
            return oLista;
        }

        public bool guardar(contactoModel oContacto)
        {
            bool respuesta;

            try
            {
                var con = new Conexion();

                using (var conexion = new SqlConnection(con.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("ps_guardar",conexion);

                    cmd.Parameters.AddWithValue("nombre",oContacto.nombre);
                    cmd.Parameters.AddWithValue("telefono",oContacto.telefono);
                    cmd.Parameters.AddWithValue("correo",oContacto.correo);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();
                }
                respuesta = true;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                respuesta=false;
            }

            return respuesta;
        }

        public bool actualizar(contactoModel oContacto)
        {
            bool respuesta;

            try
            {
                var con = new Conexion();

                using (var conexion = new SqlConnection(con.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("ps_actualizar", conexion);

                    cmd.Parameters.AddWithValue("id",oContacto.id);
                    cmd.Parameters.AddWithValue("nombre", oContacto.nombre);
                    cmd.Parameters.AddWithValue("telefono", oContacto.telefono);
                    cmd.Parameters.AddWithValue("correo", oContacto.correo);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();
                }
                respuesta = true;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                respuesta = false;
            }

            return respuesta;
        }

        public bool eliminar(int id)
        {
            bool respuesta;

            try
            {
                var con = new Conexion();

                using (var conexion = new SqlConnection(con.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("ps_eliminar", conexion);

                    cmd.Parameters.AddWithValue("id", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();
                }
                respuesta = true;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                respuesta = false;
            }

            return respuesta;
        }
    }
}
