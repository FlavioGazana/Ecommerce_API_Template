using Template.Interfaces;
using Template.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Template.Entity;

namespace Template.Controllers
{
    [ApiController]
    [Route("bookzapi/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost]
        public IActionResult CreateCategory([FromForm] CategoryViewModel categoryView)
        {
            Category Category = new Category(categoryView.category_name);
            _categoryService.CreateCategory(Category);
            return Ok();

        }

        [HttpGet]
        public IActionResult GetCategories()
        {
            try
            {
                List<Category> categories = _categoryService.GetCategories();
                return Ok(categories);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetCategoryById(int id)
        {
            try
            {
                Category sougth_category = _categoryService.GetCategoryById(id);
                return Ok(sougth_category);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("{id}/subcategories")]
        public IActionResult GetSubcategoriesByCategoryId(int id)
        {
            try
            {
                List<Subcategory> subcategories = _categoryService.GetSubcategoriesByCategoryId(id);
                return Ok(subcategories);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("{id}/products")]
        public IActionResult GetProductsByCategoryId(int id)
        {
            try
            {
                List<Product> products = _categoryService.GetProductsByCategoryId(id);
                return Ok(products);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

    }
}
