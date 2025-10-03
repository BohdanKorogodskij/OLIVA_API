using Confiti.MoySklad.Remap.Entities;
using Confiti.MoySklad.Remap.Queries;
using Microsoft.AspNetCore.Mvc;
using OLIVA_API.Entities;
using OLIVA_API.Services.Abstract;
using OLIVA_API.Services.Concrete;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OLIVA_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DownloadMoySkladController : ControllerBase
    {
        //поле для работы контроллера
        private readonly ILogger<TovarMainController> _logger;

        private IDownloadFronMoySklad _downloadFromMySklad;
        private IDBUpdate _dbUpdate;
        private IRESEEDIdent _reseedIdent;
        private ICleanTovarTable _cleanTovarTable;
        private ISpecifyImagesForTovarIntoDB _specifyImagesForTovarIntoDB;
        private ITovarService _tovarService;

        public DownloadMoySkladController(ILogger<TovarMainController> logger,
            IDownloadFronMoySklad downloadFromMySklad,
            IDBUpdate dbUpdate,
            IRESEEDIdent reseedIdent,
            ICleanTovarTable cleanTovarTable,
            ISpecifyImagesForTovarIntoDB specifyImagesForTovarIntoDB,
            ITovarService tovarService)
        {
            _logger = logger;
            _downloadFromMySklad = downloadFromMySklad;
            _dbUpdate = dbUpdate;
            _reseedIdent = reseedIdent;
            _cleanTovarTable = cleanTovarTable;
            _specifyImagesForTovarIntoDB = specifyImagesForTovarIntoDB;
            _tovarService = tovarService;
        }

        // GET: api/<DownloadMoySkladController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            _cleanTovarTable.CleanTovarT();
            _reseedIdent.ReSeedIdent();

            int offsetVal = 0;
            const int limitVal = 1000;
            AssortmentApiParameterBuilder query = new AssortmentApiParameterBuilder();

            UpdateOffset:
            query.Offset(offsetVal);
            query.Limit(limitVal);

            List<Assortment> tovarAll = _downloadFromMySklad.DownloadTovars(query);
            

            if (tovarAll.Count != 0)
            {
                //сохранил в базе в том числе и Id товаров для вытаскивания картинок
                bool check = _dbUpdate.UpdateStart(tovarAll);
                //


                if (!check) goto BREAK;

                offsetVal += tovarAll.Count;
                Thread.Sleep(4500);
                goto UpdateOffset;
            }
            else
            {

            }
            BREAK:

            List<TovarIdOnly> tovarsImageDB = _tovarService.GetAllTovarId();

            //перебор по tovarId
            foreach (var tovarImg in tovarsImageDB)
            {
                bool resultImg = _specifyImagesForTovarIntoDB.DownloadImage(tovarImg.tovarId);
            }
            return new string[] { "ДА!", "СДЕЛАНО!" };
        }

        // GET api/<DownloadMoySkladController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<DownloadMoySkladController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<DownloadMoySkladController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<DownloadMoySkladController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
