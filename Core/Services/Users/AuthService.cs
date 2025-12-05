using Entity.DTOs.Auth;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services.Users
{
    public class AuthService
    {
        public AuthService() 
        {

        }

        public LoginResponse SignIn(LoginRequest request)
        {
            LoginResponse response = new LoginResponse();

            try
            {
                if (request != null)
                {
                    if (!string.IsNullOrWhiteSpace(request.Email.ToLower()) && !string.IsNullOrWhiteSpace(request.Password))
                    {
                        UserRepository userRepository = new UserRepository();
                        response = userRepository.GetLogin(request);
                    }
                    else
                    {
                        throw new Exception("Email and Password are required.");
                    }
                }
                else
                {
                    throw new Exception("The request is required.");
                }
            }
            catch (Exception err)
            {
                throw err;
            }

            return response;
        }
    }
}
