using Microsoft.AspNetCore.Mvc;
using sycprueba.Data;
using sycprueba.Models;

namespace sycprueba.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository _repo;

        public ProductsController(ProductRepository repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.GetProducts());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var product = _repo.GetProductsById(id);
            if (product == null)
                return NotFound("Producto no encontrado.");

            return Ok(product);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Product product)
        {
            try
            {
                _repo.CreateProduct(product);
                return StatusCode(201, "Producto creado correctamente.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); 
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }


        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] Product product)
        {
            try
            {
                var updated = _repo.UpdateProduct(id, product);

                if (!updated)
                    return NotFound("Producto no encontrado.");

                return Ok("Producto actualizado correctamente.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            if (!_repo.DeleteProduct(id))
                return NotFound("Producto no encontrado.");

            return NoContent(); // 204
        }
    }
}
