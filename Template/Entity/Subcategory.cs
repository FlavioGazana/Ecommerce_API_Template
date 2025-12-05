using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Template.Entity
{
    [Table("subcategories")]
    public class Subcategory
    {
        [Key]
        public int subcategory_id { get; set; }
        public string subcategory_name { get; set; }
        public List<Product> subcategory_products { get; set; }
        public int category_id { get; set; }

        [JsonIgnore]
        [ForeignKey("category_id")]
        public Category Category { get; set; }


        public Subcategory(string subcategory_name, int category_id)
        {
            this.subcategory_name = subcategory_name;
            subcategory_products = new List<Product>();
            this.category_id = category_id;
        }
    }
}
