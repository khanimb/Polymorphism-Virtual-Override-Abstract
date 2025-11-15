using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Virtual_Override_Abstract
{
    public class Person
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }

        public Person(string name, string surname, int age)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Name boş ola bilməz!");

            if (name.Length < 3 || name.Length > 30)
                throw new Exception("Name 3-30 simvol olmalıdır!");

            if (!char.IsUpper(name[0]))
                throw new Exception("Name böyük hərf ilə başlamalıdır!");

            if (string.IsNullOrWhiteSpace(surname))
                throw new Exception("Surname boş ola bilməz!");

            if (surname.Length < 3 || surname.Length > 35)
                throw new Exception("Surname 3-35 simvol olmalıdır!");

            if (!char.IsUpper(surname[0]))
                throw new Exception("Surname böyük hərf ilə başlamalıdır!");

            if (age <= 0)
                throw new Exception("Age düzgün daxil edilməyib!");

            Name = name;
            Surname = surname;
            Age = age;
        }
    }
}
