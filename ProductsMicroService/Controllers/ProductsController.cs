using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProductsMicroService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // GET: api/<ProductssController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "Laptop", "Mobile Phone" };
        }

        // GET api/<ProductssController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ProductssController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ProductssController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProductssController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
