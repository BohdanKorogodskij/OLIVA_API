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
    public class RESEEDIdent : IRESEEDIdent
    {
        private string connectionString = string.Empty;
        public RESEEDIdent(IConfiguration config)
        {
            connectionString = config["ConnectionStrings:DefaultConnection"];
        }
        public void ReSeedIdent()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "DBCC CHECKIDENT ('dbo.Tovar', RESEED, 0)";
                
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
