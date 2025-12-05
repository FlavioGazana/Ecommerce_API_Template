using Template.Interfaces;
using Template.Entity;
using Template.Interfaces;

namespace Template.Services
{
    public class ProductService : IProductService
    {
        private IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void CreateProduct(Product product)
        {
            _productRepository.RealCreateProduct(product);
        }

        public Product GetProductById(int id)
        {
            try
            {
                Product product = _productRepository.GetProductById(id);

                if (product == null)
                {
                    throw new Exception("Produto nao encontrado");
                }

                return product;
            }
            catch (Exception excep)
            {
                throw new Exception(excep.Message);
            }
        }

        public List<Product> GetRealProducts()
        {
            return _productRepository.GetProducts();
        }

        public List<Review> GetReviewsByProductId(int product_id)
        {

            Product sought_product = _productRepository.GetProductById(product_id);
            return sought_product.reviews;
        }

        //create a class with a text generator restfull api

        //public async Task<string> GetSummaryOfProductReviewsById(int product_id)
        //{
        //    List<Review> product_reviews = GetReviewsByProductId(product_id);
        //    Product sought_product = _productRepository.GetProductById(product_id);
        //    string all_reviews_text = "";

        //    foreach (Review review in product_reviews)
        //    {
        //        string review_content = review.review_content;
        //        all_reviews_text += $"{review_content} ";
        //    }

        //    string prompt = $"gere um resumo das seguintes avaliações do produto {sought_product.product_name} a seguir: {all_reviews_text}";

        //    string getReviewsSummary = await TextGenerator.GetSummary(prompt);

        //    return getReviewsSummary;
        //}
    }

}
