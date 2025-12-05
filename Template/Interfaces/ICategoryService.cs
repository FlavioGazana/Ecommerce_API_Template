using Template.Entity;

namespace Template.Interfaces
{
    public interface ICategoryService
    {
        void CreateCategory(Category category);
        List<Category> GetCategories();
        Category GetCategoryById(int category_id);
        List<Subcategory> GetSubcategoriesByCategoryId(int category_id);
        List<Product> GetProductsByCategoryId(int category_id);
    }
}
