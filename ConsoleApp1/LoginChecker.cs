using System;

namespace LoginApp
{
    // Login yoxlayan class
    public class LoginChecker
    {
        // Method: email və password qəbul edir, nəticə string qaytarır
        public string CheckLogin(string email, string password)
        {
            string correctEmail = "emil@code.edu.az";
            string correctPassword = "12345";

            if (email == correctEmail && password == correctPassword)
            {
                return "Giriş olundu";
            }
            else
            {
                return "Mail və yaxud parol səhvdir";
            }
        }
    }
}