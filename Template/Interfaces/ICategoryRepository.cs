using Template.Entity;

namespace Template.Interfaces
{
    public interface ICategoryRepository
    {
        List<Category> GetCategories();
        void CreateCategory(Category category);
        Category GetCategoryById(int category_id);
    }
}
