using System;
using System.Collections.Generic;

namespace SecureUserManagement
{
    public class AuthenticationService
    {
        private List<User> users = new List<User>();
        private SecurityService securityService = new SecurityService();

        public bool Register(string username, string password)
        {
            try
            {
                string hashedPassword = securityService.HashPassword(password);

                users.Add(new User(username, hashedPassword));

                securityService.Log("User registered: " + username);

                return true;
            }
            catch (Exception ex)
            {
                securityService.Log("Error: " + ex.Message);
                return false;
            }
        }

        public bool Login(string username, string password)
        {
            try
            {
                foreach (var user in users)
                {
                    if (
                        user.Username == username &&
                        securityService.VerifyPassword(password, user.HashedPassword)
                    )
                    {
                        securityService.Log("Login successful: " + username);
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                securityService.Log("Error: " + ex.Message);
                return false;
            }
        }
    }
}