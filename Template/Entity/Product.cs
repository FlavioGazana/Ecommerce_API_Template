using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Template.Entity
{
    [Table("products")]
    public class Product
    {
        [Key]
        public int product_id { get; set; }
        public string product_name { get; set; }
        public double product_price { get; set; }
        public string product_description { get; set; }
        public string product_image_path { get; set; }
        public int category_id { get; set; }

        [JsonIgnore]
        [ForeignKey("category_id")]
        public Category category { get; set; }

        public int subcategory_id { get; set; }

        [JsonIgnore]
        [ForeignKey("subcategory_id")]
        public Subcategory subcategory { get; set; }

        public List<Review> reviews { get; set; }

        public Product(string product_name, double product_price, string product_description,
                        string product_image_path, int category_id, int subcategory_id)
        {

            this.product_name = product_name;
            this.product_price = product_price;
            this.product_description = product_description;
            this.product_image_path = product_image_path;
            this.category_id = category_id;
            this.subcategory_id = subcategory_id;
            reviews = new List<Review>();

        }
    }
}
