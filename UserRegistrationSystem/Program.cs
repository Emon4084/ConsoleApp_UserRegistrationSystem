using System.CodeDom.Compiler;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static Dictionary<string, string> users = new Dictionary<string, string>();
    static void Main()
    {
        Console.Clear();
        while (true)
        {

            Console.WriteLine("====================");
            Console.WriteLine("User Registration");

            Console.WriteLine("================");

            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. View User");
            Console.WriteLine("4. Continue");
            Console.WriteLine("5. Close");

            Console.WriteLine("\nSelect an option: ");

            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Register();
                    break;

                case "2":
                    LoginUser();
                    break;

                case "3":
                    ViewUser();
                    break;

                case "4":
                    Pause();
                    break;

                case "5":
                    Exit();
                    break;
            }
        }
    }

    static void Register()
    {
        Console.Clear();

        Console.WriteLine("======= Register User =======");

        Console.Write("User Name: ");
        string username = Console.ReadLine();

        if(users.ContainsKey(username))
        {
            Console.WriteLine("Username already exists. Please choose a different username.");
            Pause();
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine();

        string strength = CheckPasswordStrength(password);

        Console.WriteLine($"Password Strength: {strength}");

        string hash = GenrateSHA256(password);

        users.Add(username, hash);

        Console.WriteLine("\nUser registered successfully!");
        Console.WriteLine("Password Hashed And Stored");
        Pause();
    }

    static string CheckPasswordStrength(string password)
    {
        int score = 0;

        if (password.Length >= 8)
            score++;

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSpecial = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c))
                hasUpper = true;
            else if (char.IsLower(c))
                hasLower = true;
            else if (char.IsDigit(c))
                hasDigit = true;
            else
                hasSpecial = true;
        }

        if (hasUpper) score++;
        if (hasLower) score++;
        if (hasDigit) score++;
        if (hasSpecial) score++;

        if (score <= 2)
            return "Weak";
        else if (score <= 4)
            return "Medium";
        else
            return "Strong";
    }

    static string GenrateSHA256(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(
                Encoding.UTF8.GetBytes(input));

            StringBuilder builder = new StringBuilder();

            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }
    }

    static void LoginUser()
    {
        Console.Clear();

        Console.WriteLine("===== LOGIN =====");

        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        if (!users.ContainsKey(username))
        {
            Console.WriteLine("\nUser Not Found.");
            Pause();
            return;
        }

        string enteredHash = GenrateSHA256(password);

        if (users[username] == enteredHash)
        {
            Console.WriteLine("\nLogin Successful.");
        }
        else
        {
            Console.WriteLine("\nInvalid Password.");
        }

        Pause();
    }

    static void ViewUser()
    {
        Console.Clear();

        Console.WriteLine("===== STORED USERS =====");

        if (users.Count == 0)
        {
            Console.WriteLine("No Users Registered.");
        }
        else
        {
            foreach (var user in users)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Username : " + user.Key);
                Console.WriteLine("Hash     : " + user.Value);
            }
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress Enter To Continue...");
        Console.ReadLine();
    }

    static void Exit()
    {
        Console.WriteLine("Exiting the application. Goodbye!");
        Environment.Exit(0);
    }
}
