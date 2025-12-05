using Bookz.Interfaces;
using Bookz.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Template.Entity;

namespace Bookz.Controllers
{
    [ApiController]
    [Route("bookzapi/subcategories")]
    public class SubcategoryController : ControllerBase
    {
        private readonly ISubcategoryService _subcategoryService;
        public SubcategoryController(ISubcategoryService subcategoryService)
        {
            _subcategoryService = subcategoryService;
        }

        [HttpPost]
        public IActionResult CreateSubcategory([FromForm] SubcategoryViewModel subcategoryView)
        {
            Subcategory Subcategory = new Subcategory(subcategoryView.subcategory_name, subcategoryView.category_id);
            _subcategoryService.CreateSubcategory(Subcategory);
            return Ok();
        }

        [HttpGet]
        public IActionResult GetSubcategories()
        {
            try
            {
                List<Subcategory> subcategories = _subcategoryService.GetSubcategories();
                return Ok(subcategories);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetSubcategoryById(int id)
        {
            try
            {
                Subcategory sougth_subcategory = _subcategoryService.GetSubcategoryById(id);
                return Ok(sougth_subcategory);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("{id}/products")]
        public IActionResult GetProductsBySubcategoryId(int id)
        {
            try
            {
                List<Product> products = _subcategoryService.GetProductsBySubcategoryId(id);
                return Ok(products);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }
    }
}
