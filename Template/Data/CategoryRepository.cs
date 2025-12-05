using Microsoft.EntityFrameworkCore;
using Template.Entity;
using Template.Interfaces;
namespace Template.Data
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ConnectionContext _ccontext;

        public CategoryRepository(ConnectionContext context)
        {
            _ccontext = context;
        }
        public List<Category> GetCategories()
        {
            return _ccontext.Categories.ToList();
        }
        public void CreateCategory(Category category)
        {
            _ccontext.Categories.Add(category);
            _ccontext.SaveChanges();
        }

        public Category GetCategoryById(int category_id)
        {
            Category sought_category = _ccontext.Categories
                .Include(c => c.category_subcategories)
                .Include(c => c.category_products)
                .FirstOrDefault(c => c.category_id == category_id);

            return sought_category;
        }
    }
}
