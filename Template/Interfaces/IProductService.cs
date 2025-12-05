using Template.Entity;

namespace Template.Interfaces
{
    public interface IProductService
    {
        void CreateProduct(Product product);
        Product GetProductById(int id);
        List<Product> GetRealProducts();
        List<Review> GetReviewsByProductId(int id);
        //Task<string> GetSummaryOfProductReviewsById(int product_id);
    }
}
