using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using sycprueba.Data;
using sycprueba.Models;

namespace sycprueba.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryRepository _repo;

        public CategoriesController(CategoryRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.GetCategories());
        }

    }
}
