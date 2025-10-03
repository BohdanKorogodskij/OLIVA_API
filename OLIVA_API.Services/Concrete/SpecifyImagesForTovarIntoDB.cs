using Confiti.MoySklad.Remap.Api;
using Confiti.MoySklad.Remap.Client;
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
    public class SpecifyImagesForTovarIntoDB : ISpecifyImagesForTovarIntoDB
    {
        private string connectionString = string.Empty;
        public SpecifyImagesForTovarIntoDB(IConfiguration config)
        {
            connectionString = config["ConnectionStrings:DefaultConnection"];
        }
        public List<ImgOfTovar> GetAllTovarIdImg()
        {
            List<ImgOfTovar> imgTovar = new List<ImgOfTovar>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT " +
                    "ImageName, " +
                    "TovarId " +
                    "FROM dbo.ImageOfTovarId ORDER BY Id";
                SqlCommand command = new SqlCommand(sql, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        imgTovar.Add(new ImgOfTovar
                        {
                            ImgPath = reader["ImageName"].ToString(),
                            TovarId = Convert.ToInt32(reader["TovarId"])
                        });
                    }
                    connection.Close();
                }
            }
            return imgTovar;
        }

        public bool SpecifyImage(string tovarId)
        {
            bool result = false;
            var credentials = new MoySkladCredentials()
            {
                //AccessToken = "d793c616291050f8f22b9200ff823d5ccc5f7f1a"
                // или
                Username = "admin@oliva",
                Password = "9897710957",
            };
            var api = new MoySkladApi(credentials);
            var imagesResponse = api.Product.Images.GetAllAsync(Guid.Parse(tovarId));
            foreach (Image image in imagesResponse.Result.Payload.Rows)
            {
                //соединить в базе картинку и товар


                var imageDataResponse = api.Product.Images.DownloadAsync(image);

                using (imageDataResponse.Result.Payload)
                {
                    if (imageDataResponse.Result.Payload is MemoryStream memoryStream)
                    {
                        var imageData = memoryStream.ToArray();
                        using (var ms = new MemoryStream(imageData))
                        {
                            using (var fs = new FileStream("wwwroot/images/" + $"{image.Filename}", FileMode.Create))
                            {
                                ms.WriteTo(fs);
                            }
                        }
                        // обработать изображение
                    }
                }
            }
            return result;
        }
    }
}
