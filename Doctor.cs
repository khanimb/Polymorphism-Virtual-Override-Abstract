using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Virtual_Override_Abstract
{
    class Doctor
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }


        public Doctor(string fullName, int age, string email, string address)
        {
            FullName = fullName;
            Age = age;
            Email = email;
            Address = address;
        }
    }
}
