using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Template.Entity
{
    [Table("users")]
    public class User
    {
        [Key]
        public int user_id { get; private set; }
        public string user_name { get; private set; }
        public string user_email { get; private set; }
        public string password { get; private set; }

        public User(string user_name, string user_email, string password)
        {
            this.user_name = user_name;
            this.user_email = user_email;
            this.password = password;
        }

    }
}
