using System;

namespace LoginApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var loginChecker = new LoginChecker();

            Console.Write("Email daxil edin: ");
            string email = Console.ReadLine();

            Console.Write("Parol daxil edin: ");
            string password = Console.ReadLine();

            string result = loginChecker.CheckLogin(email, password);
            Console.WriteLine(result);
        }
    }
}