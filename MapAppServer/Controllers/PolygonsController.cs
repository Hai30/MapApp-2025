using Microsoft.AspNetCore.Mvc;
using MapAppServer.Data;
using MapAppServer.Models;
using MongoDB.Driver;

namespace MapAppServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolygonsController : ControllerBase
    {
        private readonly IMongoCollection<PolygonModel> _polygons;

        public PolygonsController(MongoDbContext context)
        {
            _polygons = context.Polygons;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var polygons = await _polygons.Find(_ => true).ToListAsync();
                return Ok(polygons);
            }
            catch (Exception ex)
            {
                Console.WriteLine("GET /api/polygons failed:");
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PolygonModel polygon)
        {
            if (polygon.Coordinates == null || polygon.Coordinates.Count == 0)
                return BadRequest("Invalid polygon data");

            await _polygons.InsertOneAsync(polygon);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAll()
        {
            await _polygons.DeleteManyAsync(Builders<PolygonModel>.Filter.Empty);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _polygons.DeleteOneAsync(p => p.Id == id);
            if (result.DeletedCount == 0)
                return NotFound();

            return Ok();
        }

    }
}
