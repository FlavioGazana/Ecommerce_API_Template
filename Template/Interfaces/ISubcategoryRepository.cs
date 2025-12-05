using Template.Entity;

namespace Template.Interfaces
{
    public interface ISubcategoryRepository
    {
        List<Subcategory> GetSubcategories();
        void CreateSubcategory(Subcategory subcategory);
        Subcategory GetSubcategoryById(int subcategory_id);
    }
}
