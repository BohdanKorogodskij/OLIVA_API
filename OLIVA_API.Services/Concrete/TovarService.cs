using Microsoft.Extensions.Configuration;
using OLIVA_API.Entities;
using OLIVA_API.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Concrete
{
    public class TovarService : ITovarService
    {
        private string connectionString = string.Empty;
        public TovarService(IConfiguration config)
        {
            connectionString = config["ConnectionStrings:DefaultConnection"];
        }
        public List<Tovar> GetAllTovars(int? offset = 0, int? fetchNext = 0)
        {
            List<Tovar> tovarAll = new List<Tovar>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT " +
                    "Id, " +
                    "Name, " +
                    "SalePrice, " +
                    "Description, " +
                    "FROM dbo.Tovar ORDER BY id OFFSET @offset ROWS FETCH NEXT @fetchNext ROWS ONLY";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@offset", offset);
                command.Parameters.AddWithValue("@fetchNext", fetchNext);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tovarAll.Add(new Tovar
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            SalePrice = Convert.ToInt32(reader["SalePrice"]),
                            Description = reader["Description"].ToString()
                        });
                    }
                    connection.Close();
                }
            }
            return tovarAll;
        }
    }
}
