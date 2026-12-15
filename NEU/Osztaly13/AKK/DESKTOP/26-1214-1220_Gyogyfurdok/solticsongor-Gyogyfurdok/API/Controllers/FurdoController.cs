using GyogyfurdokLib;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FurdoController : ControllerBase
    {
        readonly IFurdoStore _store;
        public FurdoController(IFurdoStore store)
        {
            _store = store;
        }

        [HttpGet]
        public IEnumerable<Furdo> Get() => _store.GetAll();

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var f = _store.GetById(id);
            if (f == null) return NotFound();
            return Ok(f);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Furdo uj)
        {
            if (!_store.AddNew(uj)) return BadRequest();
            return Ok(uj);
        }
    }
}
