using Confiti.MoySklad.Remap.Entities;
using OLIVA_API.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Abstract
{
    public interface IDBUpdate
    {
        public bool UpdateStart(List<Assortment> tovar);
        public List<ImgOfTovar> GetAllTovarIdImg();
    }
}
