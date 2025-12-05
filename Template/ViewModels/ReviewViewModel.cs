namespace Template.ViewModels
{
    public class ReviewViewModel
    {
        public int user_id { get; set; }
        public int product_id { get; set; }
        public DateTime review_data { get; set; }
        public double review_score { get; set; }
        public string review_content { get; set; }
    }
}
