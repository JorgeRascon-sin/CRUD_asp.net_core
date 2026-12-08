using Microsoft.Data.SqlClient;
using System.Data;

namespace CrudPractica.Datos
{
    public class Conexion
    {
        private string conexion = string.Empty;

        public Conexion()
        {
            //esto sirve para optener la cadena de conexion que esta en el archivo appsettings.json
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

            conexion = builder.GetSection("ConnectionStrings:ConexionSQL").Value;
        }

        public string getCadenaSQL()
        {
            return conexion;
        }
    }
}
