using Oracle.ManagedDataAccess.Client;
using sycprueba.Models;
using System.Data;

namespace sycprueba.Data
{
    public class CategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleConnection");
        }

        public List<Category> GetCategories()
        {
            var lista = new List<Category>();

            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM CATEGORIA";
            cmd.CommandType = CommandType.Text;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var name = reader["NOMBRE"]?.ToString()?.Trim();

                lista.Add(new Category
                {
                    CategoryId = Convert.ToInt32(reader["ID_CATEGORIA"]),
                    Name = Capitalize(name)
                });
            }

            return lista;
        }

        private string Capitalize(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }
    }

}