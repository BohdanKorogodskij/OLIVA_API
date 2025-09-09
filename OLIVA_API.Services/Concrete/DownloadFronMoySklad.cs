using Confiti.MoySklad.Remap.Api;
using Confiti.MoySklad.Remap.Client;
using Confiti.MoySklad.Remap.Entities;
using Confiti.MoySklad.Remap.Queries;
using OLIVA_API.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Concrete
{
    public class DownloadFronMoySklad : IDownloadFronMoySklad
    {
        public List<Assortment> DownloadTovars(AssortmentApiParameterBuilder? query)
        {
            List<Assortment> tovarAll = GetMoySkladAsync(query).Result.Payload.Rows.ToList();
            return tovarAll;
        }

        static Task<ApiResponse<Confiti.MoySklad.Remap.Entities.EntitiesResponse<Confiti.MoySklad.Remap.Entities.Assortment>>> GetMoySkladAsync(AssortmentApiParameterBuilder? query)
        {
            var credentials = new MoySkladCredentials()
            {
                //AccessToken = "your-access-token"
                // или
                Username = "admin@oliva",
                Password = "9897710957",
            };
            var api = new MoySkladApi(credentials);
            var response = api.Assortment.GetAllAsync(query);
            return response;
        }
    }
}
