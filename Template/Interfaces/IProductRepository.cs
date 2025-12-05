using Template.Entity;

namespace Template.Interfaces
{
    public interface IProductRepository
    {
        void RealCreateProduct(Product product);

        List<Product> GetProducts();

        Product GetProductById(int product_id);

    }
}
