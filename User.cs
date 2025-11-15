using System;

namespace Polymorphism_Virtual_Override_Abstract
{
    public class User
    {
        private string _username;
        private string _password;
        private int _age;

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.", nameof(Username));
                _username = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Age), "Age cannot be negative.");
                _age = value;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Password cannot be empty.", nameof(Password));
                if (value.Length < 8)
                    throw new ArgumentException("Password must be at least 8 characters long.", nameof(Password));
                if (!ValidatePasswordComplexity(value))
                    throw new ArgumentException("Password must contain at least one uppercase letter and at least one digit.", nameof(Password));

                _password = value;
            }
        }

        public User(string username, string password, int age = 0)
        {
            Username = username;
            Password = password;
            Age = age;
        }

        private static bool ValidatePasswordComplexity(string password)
        {
            bool hasUpper = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsDigit(c)) hasDigit = true;
                if (hasUpper && hasDigit) return true;
            }

            return false;
        }

        public override string ToString() => $"{Username} (Age: {Age})";
    }
}
