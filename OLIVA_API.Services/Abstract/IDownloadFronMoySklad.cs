using Confiti.MoySklad.Remap.Entities;
using Confiti.MoySklad.Remap.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Abstract
{
    public interface IDownloadFronMoySklad
    {
        List<Assortment> DownloadTovars(AssortmentApiParameterBuilder? query);
    }
}
