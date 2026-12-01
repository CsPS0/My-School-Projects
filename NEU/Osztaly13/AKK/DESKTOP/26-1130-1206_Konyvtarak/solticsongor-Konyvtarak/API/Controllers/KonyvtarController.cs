using Microsoft.AspNetCore.Mvc;
using KonyvtarLib;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KonyvtarController : ControllerBase
{
    readonly IKonyvtarStore _store;

    public KonyvtarController(IKonyvtarStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IEnumerable<Konyvtar> Get()
    {
        return _store.GetAll();
    }

    [HttpGet("{id}")]
    public ActionResult<Konyvtar> Get(int id)
    {
        Konyvtar? konyvtar = _store.GetById(id);
        if (konyvtar == null)
        {
            return NotFound();
        }
        return konyvtar;
    }

    [HttpPost]
    public IActionResult Post([FromBody] Konyvtar value)
    {
        if (!_store.AddNew(value))
        {
            return BadRequest();
        }
        return Ok();
    }
}
