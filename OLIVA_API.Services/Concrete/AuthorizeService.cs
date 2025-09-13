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
    //сырой класс по работе с данными пользователей, не доделал!
    public class AuthorizeService : IAuthentication
    {
        //поле для конекшена
        private string connectionString = string.Empty;
        //конструктор класса с инитами
        public AuthorizeService(
            //приходит конекшн из appsettings.json
            IConfiguration config
            )
        {
            //инициализация конекшена к базе данных
            connectionString = config["ConnectionStrings:DefaultConnection"];
        }
        //метод по работе - добавления новой роли каким-то пользователям
        public int AddRole(
            //параметр - имя новой роли
            string roleName
            )
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO dbo.Role(Name) VALUES(@Name)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", roleName);
                    int result = command.ExecuteNonQuery();
                    connection.Close();
                    return result;
                }
            }
        }

        public List<Role> GetAllRoles()
        {
            List<Role> role = new List<Role>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Name FROM dbo.Role";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        role.Add(new Role
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                    connection.Close();
                    return role;
                }
            }
        }
    }
}
