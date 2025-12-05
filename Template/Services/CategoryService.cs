using Template.Interfaces;
using Template.Entity;

namespace Template.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public void CreateCategory(Category category)
        {
            _categoryRepository.CreateCategory(category);
        }

        public List<Category> GetCategories()
        {
            return _categoryRepository.GetCategories();
        }
        public Category GetCategoryById(int category_id)
        {
            try
            {
                Category category = _categoryRepository.GetCategoryById(category_id);

                if (category == null)
                {
                    throw new Exception("Categoria não encontrada");
                }

                return category;
            }
            catch (Exception error)
            {
                throw new Exception(error.Message);
            }
        }

        public List<Subcategory> GetSubcategoriesByCategoryId(int category_id)
        {
            Category category = _categoryRepository.GetCategoryById(category_id);
            return category.category_subcategories;
        }

        public List<Product> GetProductsByCategoryId(int category_id)
        {
            Category category = _categoryRepository.GetCategoryById(category_id);
            return category.category_products;
        }
    }
}
