using ecommerce.Models;
using System.Collections.Generic;
using System.Data.SQLite;

//namespace ecommerce.Services
//{
    public class ProductRepository
    {
        private string dbDir;
        private string dbPathFull;
        private string baseDir;
        private string _connectionString;

        public List<Product> GetProducts()
        {
            baseDir = "C:/Users/Muhammad Ridlo/OneDrive/project/ecommerce/ecommerce/";
            dbDir = Path.Combine(baseDir, "Database");
            dbPathFull = Path.Combine(dbDir, "ecommerce.db");
            //MessageBox.Show(dbPathFull);
            _connectionString = $"Data Source={dbPathFull};Version=3;";
            var products = new List<Product>();

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                string query = "SELECT Id, Name, Description, Price, Stock, Rating FROM Products";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.GetString(2),
                            Price = reader.GetDecimal(3),
                            Stock = reader.GetInt32(4)
                        });
                    }
                }
            }

        //MessageBox.Show("jir datanya dapet");
            return products;
        }
    }
//}
