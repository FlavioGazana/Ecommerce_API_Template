namespace Template.ViewModels
{
    public class UserViewModel //view models serão as models formatadas e prontas para utilizar nos métodos da service, repository e controller
    {
        public string user_name { get; set; }
        public string user_email { get; set; }
        public string password { get; set; }
    }
}
