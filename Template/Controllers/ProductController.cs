using Template.Interfaces;
using Template.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Template.Entity;

namespace Template.Controllers
{
    [ApiController]
    [Route("bookzapi/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public IActionResult CreateProduct([FromForm] ProductViewModel productView)
        {
            var filePath = Path.Combine("Storage", productView.product_image.FileName); //função do formfile

            using (Stream fileStream = new FileStream(filePath, FileMode.Create))
            {
                productView.product_image.CopyTo(fileStream);
            }


            var Product = new Product(productView.product_name,
                                      productView.product_price,
                                      productView.product_description,
                                      filePath,
                                      productView.category_id,
                                      productView.subcategory_id);

            _productService.CreateProduct(Product);
            return Ok();
        }

        [HttpGet]
        public IActionResult GetRealProducts()
        {
            try
            {
                List<Product> products = _productService.GetRealProducts();

                return Ok(products);
            }

            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }


        [HttpGet("{id}")]
        public IActionResult FindById(int id)
        {
            try
            {
                Product sought_product = _productService.GetProductById(id);

                return Ok(sought_product);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("/reviews")]
        public IActionResult GetReviewsByProductId(int product_id)
        {
            try
            {
                List<Review> product_reviews = _productService.GetReviewsByProductId(product_id);
                return Ok(product_reviews);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        //[HttpGet("{id}/summaryreviews")]
        //public async Task<IActionResult> GetSummaryOfProductReviewsById(int id)
        //{
        //    try
        //    {
        //        string summary = await _productService.GetSummaryOfProductReviewsById(id);
        //        return Ok(summary);
        //    }
        //    catch (Exception error)
        //    {
        //        return BadRequest(error.Message);
        //    }
        //}

    }
}
