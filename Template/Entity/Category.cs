using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Template.Entity
{
    [Table("categories")]
    public class Category
    {
        [Key]
        public int category_id { get; set; }
        public string category_name { get; set; }
        public List<Product> category_products { get; set; }
        public List<Subcategory> category_subcategories { get; set; }



        public Category(string category_name)
        {
            this.category_name = category_name;
            this.category_products = new List<Product>();
            this.category_subcategories = new List<Subcategory>();
        }
    }
}

