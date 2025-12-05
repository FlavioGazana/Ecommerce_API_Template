using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Template.Entity
{
    [Table("reviews")]
    public class Review
    {
        [Key]
        public int review_id { get; set; }
        public DateTime review_date { get; set; }
        public double review_score { get; set; }
        public string review_content { get; set; }
        public int user_id { get; set; }
        public int product_id { get; set; }

        [JsonIgnore]
        [ForeignKey("product_id")]
        public Product product { get; set; }

        public Review(int user_id, int product_id, DateTime review_date, double review_score, string review_content)
        {
            this.user_id = user_id;
            this.product_id = product_id;
            this.review_date = review_date;
            this.review_score = review_score;
            this.review_content = review_content;
        }
    }


}
