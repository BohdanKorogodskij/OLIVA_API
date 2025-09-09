using Microsoft.Extensions.Configuration;
using OLIVA_API.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Concrete
{
    public class CleanTovarTable : ICleanTovarTable
    {
        private string connectionString = string.Empty;
        public CleanTovarTable(IConfiguration config)
        {
            connectionString = config["ConnectionStrings:DefaultConnection"];
        }
        public void CleanTovarT()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM dbo.Tovar";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
