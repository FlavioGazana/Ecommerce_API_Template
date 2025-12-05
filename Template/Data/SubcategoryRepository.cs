using Template.Interfaces;
using Microsoft.EntityFrameworkCore;
using Template.Entity;

namespace Template.Data
{
    public class SubcategoryRepository : ISubcategoryRepository
    {
        private readonly ConnectionContext _scontext;

        public SubcategoryRepository(ConnectionContext context)
        {
            _scontext = context;
        }

        public List<Subcategory> GetSubcategories()
        {
            return _scontext.Subcategories.ToList();
        }
        public void CreateSubcategory(Subcategory subcategory)
        {
            Category category = _scontext.Categories.FirstOrDefault(c => c.category_id == subcategory.category_id);
            _scontext.Subcategories.Add(subcategory);
            category.category_subcategories.Add(subcategory);
            _scontext.SaveChanges();
        }
        public Subcategory GetSubcategoryById(int subcategory_id)
        {
            Subcategory sought_subcategory = _scontext.Subcategories
                .Include(s => s.subcategory_products)
                .FirstOrDefault(s => s.subcategory_id == subcategory_id);

            return sought_subcategory;
        }
    }
}
