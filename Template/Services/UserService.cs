using Template.Interfaces;
using Template.Entity;

namespace Template.Services
{
    public class UserService : IUserService
    {
        private IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User FindById(int id)
        {
            throw new NotImplementedException();
        }

        public void CreateUser(User user)
        {
            _userRepository.RealCreateUser(user);
        }

        public List<User> GetUsers()
        {
            return _userRepository.GetUsers();
        }

        public bool Login(string username, string password)
        {
            List<User> users = _userRepository.GetUsers();
            bool loggeduser = false;

            foreach (User user in users)
            {
                if (user.user_name == username & user.password == password)
                {
                    loggeduser = true;
                    break;
                }
            }

            return loggeduser;
        }
    }
}
