using Confiti.MoySklad.Remap.Entities;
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
    public class DBUpdate : IDBUpdate
    {
        private string connectionString = string.Empty;
        public DBUpdate(IConfiguration config)
        {
            connectionString = config["ConnectionStrings:DefaultConnection"];
        }

        public bool UpdateStart(List<Assortment> tovar)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "INSERT INTO dbo.Tovar(" +
                    "Name, " +
                    "SalePrice, " +
                    "Description, " +
                    "TovarIdSklad) VALUES(" +
                                        "@Name, " +
                                        "@SalePrice, " +
                                        "@Description, " +
                                        "@TovarIdSklad)";
                foreach (Assortment item in tovar)
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", item.Product.Name);
                        command.Parameters.AddWithValue("@SalePrice", item.Product.SalePrices[0].Value);
                        command.Parameters.AddWithValue("@Description", item.Product.Description == string.Empty || item.Product.Description == null ? "Описание отсутствует" : item.Product.Description);
                        command.Parameters.AddWithValue("@TovarIdSklad", item.Product.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            return true;
        }
    }
}
