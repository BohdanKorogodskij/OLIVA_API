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
        bool DownloadImage(string tovarId);
        public List<ImgOfTovar> GetTovarIdImg(string id);
        bool SpecifyImageToTovar(string tovarId, string imgName);
    }
}
