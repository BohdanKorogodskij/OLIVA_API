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
        private ISpecifyImagesForTovarIntoDB _specifyImagesForTovarIntoDB;
        
        private string connectionString = string.Empty;
        public TovarService(IConfiguration config, ISpecifyImagesForTovarIntoDB specifyImagesForTovarIntoDB)
        {
            connectionString = config["ConnectionStrings:DefaultConnection"];
            _specifyImagesForTovarIntoDB = specifyImagesForTovarIntoDB;
        }

        public List<TovarIdOnly> GetAllTovarId()
        {
            List<TovarIdOnly> tovarIdAll = new List<TovarIdOnly>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT " +
                    "TovarIdSklad " +
                    "FROM dbo.Tovar ORDER BY Id";
                SqlCommand command = new SqlCommand(sql, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tovarIdAll.Add(new TovarIdOnly
                        {
                            tovarId = reader["TovarIdSklad"].ToString()
                        });
                    }
                    connection.Close();
                }
            }
            return tovarIdAll;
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
                    "Description," +
                    "TovarIdSklad " +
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
                            Description = reader["Description"].ToString(),//https://localhost:7064/images/
                            img = _specifyImagesForTovarIntoDB.GetTovarIdImg(reader["TovarIdSklad"].ToString()).FirstOrDefault("https://localhost:7064/images/082_original.jpg"),
                            tovarId = reader["TovarIdSklad"].ToString()
                            //imgPath = _specifyImagesForTovarIntoDB.GetTovarIdImg(reader["TovarIdSklad"].ToString()).FirstOrDefault(new ImgOfTovar
                            //{
                            //    Path = "https://localhost:7064/images/082_original.jpg",
                            //    TovarId = "123"
                            //})
                        });
                    }
                    connection.Close();
                }
            }
            return tovarAll;
        }
    }
}
