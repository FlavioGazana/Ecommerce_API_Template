using Template.Entity;

namespace Template.Interfaces
{
    public interface IUserService
    {
        void CreateUser(User user);
        User FindById(int id);

        List<User> GetUsers();

        bool Login(string username, string password);
    }
}
