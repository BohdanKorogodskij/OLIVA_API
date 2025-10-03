using Confiti.MoySklad.Remap.Api;
using Confiti.MoySklad.Remap.Client;
using Microsoft.AspNetCore.Mvc;
using OLIVA_API.Entities;
using OLIVA_API.Services.Abstract;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OLIVA_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TovarMainController : ControllerBase
    {
        private readonly ILogger<TovarMainController> _logger;
        private ITovarService _tovarService;
        private IDownloadTovar _downloadTovar;
        private IDBUpdate _dbUpdate;


        public TovarMainController(ILogger<TovarMainController> logger,
            ITovarService tovarService,
            IDownloadTovar downloadTovar,
            IDBUpdate dbUpdate)
        {
            _logger = logger;
            _tovarService = tovarService;
            _downloadTovar = downloadTovar;
            _dbUpdate = dbUpdate;
        }

        // GET: api/<TovarMainController>
        [HttpGet]
        //public IEnumerable<Tovar> GetAllTovars()
        public IEnumerable<Tovar> Get(int? offset = 0, int? fetchNext = 10)
        {
            List<Tovar> tovars = _tovarService.GetAllTovars(offset, fetchNext);
            //test
            //bool resultDownloadImg = _saveImgFromMoySklad.SaveImg();
            return tovars;
        }

        // GET api/<TovarMainController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<TovarMainController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<TovarMainController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<TovarMainController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
