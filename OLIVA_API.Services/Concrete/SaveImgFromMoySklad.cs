using OLIVA_API.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace OLIVA_API.Services.Concrete
{
    public class SaveImgFromMoySklad : ISaveImgFromMoySklad
    {
        public bool SaveImg()
        {
            bool result = false;
            using (WebClient client = new WebClient())
            {
                string urlForDownloadImg = @"https://api.moysklad.ru/api/remap/1.2/entity/product/c74af8ff-65ed-11ea-0a80-0559006e9ec6/images";
                string savePath = "test.jpg";
                client.Headers.Set("Authorization", "admin@oliva:9897710957");
                //client.Headers.Set("Content-Type", "application/json");
                client.Headers.Set("Accept-Encoding", "gzip");
                //client.QueryString.Add("login", "admin@oliva");
                //client.QueryString.Add("password", "9897710957");
                client.DownloadFile(urlForDownloadImg, savePath);
            }
                return result;
        }
    }
}
