using Store.Application.Services.Interfaces;
using Store.Infrastructure.Repositories;

namespace Store.Application.Services
{
    public class GoogleAuthService : IAuthService
    {
        public bool Authenticate(string username, string password)
        {
            if (username == "Alex" && password == "1")
            {
                UserRepository userRepository = new UserRepository();
                Console.WriteLine(userRepository.Test); // 42

                return true;
            }
            return false;
        }
    }
}
