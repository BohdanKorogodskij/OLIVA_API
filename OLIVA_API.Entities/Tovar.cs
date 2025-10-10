using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Entities
{
    public class Tovar
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int SalePrice { get; set; }
        public string Description { get; set; }
        public string img { get; set; }
        public string tovarId { get; set; }
        //public List<ImgOfTovar> imgPath { get; set; }
        //public ImgOfTovar imgPath { get; set; }
    }
}
