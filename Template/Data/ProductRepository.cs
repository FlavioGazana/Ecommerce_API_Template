using Microsoft.EntityFrameworkCore;
using Template.Entity;
using Template.Interfaces;

namespace Template.Data
{
    public class ProductRepository : IProductRepository
    {
        private readonly ConnectionContext _pcontext;
        public ProductRepository(ConnectionContext pcontext)
        {
            _pcontext = pcontext;
        }

        public void RealCreateProduct(Product product)
        {
            Category category = _pcontext.Categories.Include(c => c.category_products).FirstOrDefault(c => c.category_id == product.category_id);
            Subcategory subcategory = _pcontext.Subcategories.Include(s => s.subcategory_products).FirstOrDefault(s => s.subcategory_id == product.subcategory_id);
            _pcontext.Products.Add(product);
            category.category_products.Add(product);
            subcategory.subcategory_products.Add(product);
            _pcontext.SaveChanges();
        }

        public List<Product> GetProducts()
        {
            return _pcontext.Products.ToList();
        }

        public Product GetProductById(int product_id)
        {
            Product sought_product = _pcontext.Products
            .Include(p => p.reviews)
            .FirstOrDefault(p => p.product_id == product_id);

            return sought_product;
        }


    }
}
