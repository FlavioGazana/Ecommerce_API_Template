using Template.Entity;

namespace Template.ViewModels
{
    public class SubcategoryViewModel
    {
        public string subcategory_name { get; set; }
        public List<Product> subcategory_products { get; set; } = new();
        public int category_id { get; set; }
    }
}
