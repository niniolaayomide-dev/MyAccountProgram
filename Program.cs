// See https://aka.ms/new-console-template for more information
using System;
using System.ComponentModel.Design;
using System.IO;

class Program
{
    static string filePath = Path.Combine(Directory.GetCurrentDirectory(), "accounts.txt");

    static void Main()
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "");
        }

        while (true)
        {
            Console.WriteLine("\n===Welcome to Antidote Bank===");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option :");
            string choice = Console.ReadLine();

            if (choice == "1") Register();
            else if (choice == "2") Login();
            else if (choice == "3") break;
            else Console.WriteLine("Invalid choice. Try again!");
        }
    }


    static void Register()
    {
        Console.Write("Enter Username :");
        string username = Console.ReadLine()?.Trim() ?? "";
        if (username == "")
        {
            Console.WriteLine("Username can't be empty.");
            return;
        }

        Console.Write("Enter password :");
        string password = Console.ReadLine() ?? "";

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            if (parts.Length >= 1 && parts[0] == username)
            {
                Console.WriteLine("User already exists!");
                return;
            }
        }

        File.AppendAllLines(filePath, new[] { username + "|" + password + "|0" });
        Console.WriteLine("Registration successful!");
    }

    static void Login()
    {
        Console.Write("Enter username :");
        string username = Console.ReadLine() ?? "";
        Console.Write("Enter password :");
        string password = Console.ReadLine() ?? "";

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)

        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split("|");
            if (parts.Length >= 2 && parts[0] == username && parts[1] == password)
            {
                Console.WriteLine("Login successful");
                BankMenu(username);
                return;

            }
        }
        Console.WriteLine("Wrong username or password!");

    }

    static void BankMenu(string username)
    {
        while (true)
        {
            Console.WriteLine("\n--- Bnak Menu ---");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Logout");
            Console.Write("Choose an option ");
            string choice = Console.ReadLine();

            if (choice == "1") Deposit(username);
            else if (choice == "2") Withdraw(username);
            else if (choice == "3") CheckBalance(username);
            else if (choice == "4") break;
            else Console.WriteLine("Invalid choice. Try again!");
        }  
    }

    static void Deposit(string username)
    {
        decimal amount;

        Console.Write("Enter deposit amount");
        string input =Console.ReadLine();
        if (!decimal.TryParse(input,out amount)||amount <= 0)
        {
            Console.WriteLine("Please enter a valid positive number. ");
            return;

        }
        if (UpdateBalance(username, amount))
          Console.WriteLine("Deposit successful!");
        else
          Console.WriteLine("Enter : could not update balance(user not found).");

    }

    static void Withdraw(string username)
    {
        decimal amount;
        Console.Write("Enter withdrawal amount. ");
        string input = Console.ReadLine();
        if (!decimal.TryParse(input, out amount)|| amount <=0)
        {
            Console.WriteLine("Please enter a valid positive number.");
            return;
        }
        decimal balance= GetBalance(username);
        if(amount< balance)

        {
            Console.WriteLine("Not enough money!");
            return;
        }

        if (UpdateBalance(username, -amount))
        Console.WriteLine("Withdrawal successful!");
        else 
        Console.WriteLine("Error: could not update balance(user not found).");

    }

    static void CheckBalance(string username)

    {
        decimal balance = GetBalance(username);
        Console.WriteLine("Your balance is: " + balance);
    } 

    static decimal GetBalance(string username)
    {
        string[]lines = File.ReadAllLines(filePath);
        foreach (string line in lines)

        {
            if (string.IsNullOrWhiteSpace(line))continue;
            string[]parts = line.Split('|');
            if (parts.Length >= 3 && parts[0] == username)

            {
                decimal b;
                if (decimal.TryParse(parts[2],out b))
                return b;
                else
                return 0m;
            }
        }
        return 0m;

    }

    static bool UpdateBalance(string username,decimal amount)

    {
        string[]lines = File.ReadAllLines(filePath);
        bool updated = false;
        
        for (int i = 0; i < lines.Length; i++)

        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))continue;
            string[]parts = line.Split('|');
            if (parts.Length >= 3 && parts[0] == username)

            {
                decimal current;
                if(!decimal.TryParse(parts[2],out current))current = 0m;
                decimal newBalance = current + amount;
                parts[2] =newBalance.ToString();
                lines[i] = string.Join("|", parts);
                updated = true;
                break;
            }
        }

        if(updated)
        {
            File.WriteAllLines(filePath,lines);
            return true;

        }
        else
        {
            return false;
        }

    }
}
