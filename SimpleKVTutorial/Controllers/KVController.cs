using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace SimpleKVTutorial.Controllers
{
    public record SetRequest(string Key, string Value);

    [Route("api")]
    [ApiController]
    public class KVController(SimpleKVLibrary.Store.IStore store) : ControllerBase
    {
        private readonly SimpleKVLibrary.Store.IStore _store = store;

        [HttpPost("set")]
        public IActionResult Set([FromBody] SetRequest request)
        {
            _store.Set(request.Key, request.Value);
            return Ok();
        }

   
        [HttpGet("get")]
        public IActionResult Get([FromQuery] string key)
        {
            var value = _store.Get<string>(key);

            if (value == null)
            {
                return NotFound();
            }
            return Ok(new Dictionary<string, string>() { { "value", value } });
        }
    }
}