using Template.Entity;

namespace Template.Interfaces
{
    public interface IUserRepository
    {
        void RealCreateUser(User user);

        List<User> GetUsers();
    }
}
