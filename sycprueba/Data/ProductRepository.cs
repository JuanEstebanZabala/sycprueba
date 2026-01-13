using Oracle.ManagedDataAccess.Client;
using sycprueba.Models;
using System.Data;

namespace sycprueba.Data
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleConnection");
        }

        private void ValidateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentException("El producto no es válido.");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("El nombre del producto es obligatorio.");

            if (product.Price < 100 || product.Price > 10000000)
                throw new ArgumentException("El precio debe estar entre 100 y 10.000.000.");

            if (product.Price % 1 != 0)
                throw new ArgumentException("El precio debe ser un número entero.");

            if (product.CategoryId <= 0)
                throw new ArgumentException("Debe seleccionar una categoría válida.");
        }

        public List<Product> GetProducts()
        {
            var lista = new List<Product>();

            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM VW_PRODUCTOS_CATEGORIA";
            cmd.CommandType = CommandType.Text;

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var categoryName = reader["NOMBRE_CATEGORIA"]?.ToString();
                lista.Add(new Product
                {
                    ProductId = Convert.ToInt32(reader["ID_PRODUCTO"]),
                    Name = reader["NOMBRE_PRODUCTO"].ToString(),
                    Price = Convert.ToDecimal(reader["PRECIO"]),
                    CategoryId = Convert.ToInt32(reader["ID_CATEGORIA"]),
                    CategoryName = Capitalize(categoryName)
                });
            }

            return lista;
        }

        public Product GetProductsById(int id)
        {
            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            var cmd = new OracleCommand(
                "SELECT * FROM VW_PRODUCTOS_CATEGORIA WHERE ID_PRODUCTO = :id",
                conn
            );
            cmd.Parameters.Add(":id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
        
            return new Product
            {
                ProductId = Convert.ToInt32(reader["ID_PRODUCTO"]),
                Name = reader["NOMBRE_PRODUCTO"].ToString(),
                Price = Convert.ToDecimal(reader["PRECIO"]),
                CategoryId = Convert.ToInt32(reader["ID_CATEGORIA"]),
                CategoryName = Capitalize(reader["NOMBRE_CATEGORIA"]?.ToString())
            };
        }

        public void CreateProduct(Product product)
        {
            ValidateProduct(product);

            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            var cmd = new OracleCommand("SP_INSERTAR_PRODUCTO", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("P_NOMBRE", product.Name.ToLower().Trim());
            cmd.Parameters.Add("P_PRECIO", product.Price);
            cmd.Parameters.Add("P_ID_CATEGORIA", product.CategoryId);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (OracleException ex) when (ex.Number == 1)
            {
                // ORA-00001 → restricción única
                throw new InvalidOperationException("Ya existe un producto con ese nombre.");
            }
        }


        public bool UpdateProduct(int id, Product product)
        {
            ValidateProduct(product);

            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            var cmd = new OracleCommand(
                @"UPDATE PRODUCTO 
                  SET NOMBRE = :nombre,
                      PRECIO = :precio,
                      ID_CATEGORIA = :categoria
                  WHERE ID_PRODUCTO = :id",
                conn
            );


            cmd.Parameters.Add(":nombre", product.Name.ToLower().Trim());
            cmd.Parameters.Add(":precio", product.Price);
            cmd.Parameters.Add(":categoria", product.CategoryId);
            cmd.Parameters.Add(":id", id);

            try
            {
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (OracleException ex) when (ex.Number == 1)
            {
                throw new InvalidOperationException("Ya existe un producto con ese nombre.");
            }
        }


        public bool DeleteProduct(int id)
        {
            using var conn = new OracleConnection(_connectionString);
            conn.Open();

            var cmd = new OracleCommand(
                "DELETE FROM PRODUCTO WHERE ID_PRODUCTO = :id",
                conn
            );
            cmd.Parameters.Add(":id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        private string Capitalize(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }
    }
}
