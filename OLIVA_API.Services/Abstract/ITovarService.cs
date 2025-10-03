using OLIVA_API.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Abstract
{
    public interface ITovarService
    {
        public List<Tovar> GetAllTovars(int? offset, int? fetchNext);
        public List<TovarIdOnly> GetAllTovarId();
    }
}
