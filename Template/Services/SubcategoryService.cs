using Template.Interfaces;
using Template.Entity;

namespace Template.Services
{
    public class SubcategoryService : ISubcategoryService
    {
        private readonly ISubcategoryRepository _subcategoryRepository;
        public SubcategoryService(ISubcategoryRepository subcategoryRepository)
        {
            _subcategoryRepository = subcategoryRepository;
        }

        public void CreateSubcategory(Subcategory subcategory)
        {
            _subcategoryRepository.CreateSubcategory(subcategory);
        }

        public List<Subcategory> GetSubcategories()
        {
            return _subcategoryRepository.GetSubcategories();
        }

        public Subcategory GetSubcategoryById(int subcategory_id)
        {
            try
            {
                Subcategory subcategory = _subcategoryRepository.GetSubcategoryById(subcategory_id);

                if (subcategory == null)
                {
                    throw new Exception("Subcategoria não encontrada");
                }

                return subcategory;
            }
            catch (Exception error)
            {
                throw new Exception(error.Message);
            }
        }

        public List<Product> GetProductsBySubcategoryId(int subcategory_id)
        {
            Subcategory subcategory = _subcategoryRepository.GetSubcategoryById(subcategory_id);
            return subcategory.subcategory_products;
        }
    }
}
