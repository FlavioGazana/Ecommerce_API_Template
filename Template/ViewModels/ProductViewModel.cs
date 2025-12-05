using Template.Entity;

namespace Template.ViewModels
{
    public class ProductViewModel
    {
        public string product_name { get; set; }
        public double product_price { get; set; }
        public string product_description { get; set; }
        public IFormFile product_image { get; set; }
        public int category_id { get; set; }
        public int subcategory_id { get; set; }
        public List<Review> reviews { get; set; } = new();
    }
}
