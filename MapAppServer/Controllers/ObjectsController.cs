using Microsoft.AspNetCore.Mvc;
using MapAppServer.Data;
using MapAppServer.Models;
using MongoDB.Driver;

namespace MapAppServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ObjectsController : ControllerBase
    {
        private readonly IMongoCollection<ObjectModel> _objects;

        public ObjectsController(MongoDbContext context)
        {
            _objects = context.Objects;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var objects = await _objects.Find(_ => true).ToListAsync();
                return Ok(objects);
            }
            catch (Exception ex)
            {
                Console.WriteLine("GET /api/objects failed:");
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ObjectModel obj)
        {
            if (string.IsNullOrEmpty(obj.Symbol))
                return BadRequest("Symbol is required");

            await _objects.InsertOneAsync(obj);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAll()
        {
            await _objects.DeleteManyAsync(Builders<ObjectModel>.Filter.Empty);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _objects.DeleteOneAsync(p => p.Id == id);
            if (result.DeletedCount == 0)
                return NotFound();

            return Ok();
        }

    }
}
