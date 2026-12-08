using Microsoft.AspNetCore.Mvc;
using AllatkertLib;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ZoosController : ControllerBase
{
    readonly IAllatkertStore _store;

    public ZoosController(IAllatkertStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IEnumerable<Allatkert> Get()
    {
        return _store.GetAll();
    }

    [HttpGet("{id}")]
    public ActionResult<Allatkert> Get(int id)
    {
        Allatkert? allatkert = _store.GetById(id);
        if (allatkert == null)
        {
            return NotFound();
        }
        return allatkert;
    }

    [HttpPost]
    public IActionResult Post([FromBody] Allatkert value)
    {
        if (!_store.AddNew(value))
        {
            return BadRequest();
        }
        return Ok();
    }
}
