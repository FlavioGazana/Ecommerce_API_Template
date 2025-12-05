using Template.Entity;

namespace Template.Interfaces
{
    public interface ISubcategoryService
    {
        void CreateSubcategory(Subcategory subcategory);
        List<Subcategory> GetSubcategories();
        Subcategory GetSubcategoryById(int subcategory_id);
        List<Product> GetProductsBySubcategoryId(int subcategory_id);
    }
}
