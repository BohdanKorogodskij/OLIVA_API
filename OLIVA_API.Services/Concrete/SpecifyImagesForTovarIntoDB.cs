using Confiti.MoySklad.Remap.Api;
using Confiti.MoySklad.Remap.Client;
using OLIVA_API.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Concrete
{
    public class SpecifyImagesForTovarIntoDB : ISpecifyImagesForTovarIntoDB
    {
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
            foreach (var image in imagesResponse.Result.Payload.Rows)
            {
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
