using Microsoft.AspNetCore.Mvc;
using BorvidekLib;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RegionsController : ControllerBase
{
    readonly IBorvidekStore _store;

    public RegionsController(IBorvidekStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IEnumerable<Borvidek> Get()
    {
        return _store.GetAll();
    }

    [HttpGet("{id}")]
    public ActionResult<Borvidek> Get(int id)
    {
        Borvidek? borvidek = _store.GetById(id);
        if (borvidek == null)
        {
            return NotFound();
        }
        return borvidek;
    }

    [HttpPost]
    public IActionResult Post([FromBody] Borvidek value)
    {
        if (!_store.AddNew(value))
        {
            return BadRequest();
        }
        return Ok();
    }
}
