using Template.Entity;

namespace Template.ViewModels
{
    public class CategoryViewModel
    {
        public string category_name { get; set; }
        public List<Product> category_products { get; set; } = new();
        public List<Subcategory> category_subcategories { get; set; } = new();

    }
}
