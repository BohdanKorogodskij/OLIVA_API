using OLIVA_API.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Abstract
{
    public interface ISpecifyImagesForTovarIntoDB
    {
        bool SpecifyImage(string tovarId);
        public List<ImgOfTovar> GetAllTovarIdImg();
    }
}
