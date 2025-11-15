using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace Polymorphism_Virtual_Override_Abstract
    {
        public class Student
        {
            private string _fullName;
            private string _groupNo;
            private int _age;

            public string Fullname
            {
                get => _fullName;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new Exception("Fullname boş ola bilməz!");

                    var parts = value.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length != 2)
                        throw new Exception("Fullname formatı: Ad + boşluq + Soyad olmalıdır (məsələn: \"Abbas Quliyev\").");

                    var name = parts[0];
                    var surname = parts[1];

                    if (name.Length < 3 || name.Length > 30)
                        throw new Exception("Ad 3-30 simvol arasında olmalıdır!");
                    if (!char.IsUpper(name[0]))
                        throw new Exception("Ad böyük hərf ilə başlamalıdır!");

                    if (surname.Length < 3 || surname.Length > 35)
                        throw new Exception("Soyad 3-35 simvol arasında olmalıdır!");
                    if (!char.IsUpper(surname[0]))
                        throw new Exception("Soyad böyük hərf ilə başlamalıdır!");

                    _fullName = $"{name} {surname}";
                }
            }

            public string GroupNo
            {
                get => _groupNo;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new Exception("GroupNo boş ola bilməz!");

                    if (!IsValidGroupNo(value))
                        throw new Exception("GroupNo formati düzgün deyil. Bir böyük hərf və ardınca 3 rəqəm olmalıdır (məsələn: P216).");

                    // ensure the numeric part is a natural number (> 0)
                    var digits = value.Substring(1);
                    if (!int.TryParse(digits, out int num) || num <= 0)
                        throw new Exception("GroupNo-dəki rəqəmlər təbii ədəd olmalıdır (0-dan böyük).");

                    _groupNo = value;
                }
            }

            public int Age
            {
                get => _age;
                set
                {
                    if (value <= 0)
                        throw new Exception("Age düzgün daxil edilməyib!");
                    _age = value;
                }
            }

            public Student(string fullname, string groupNo, int age)
            {
                Fullname = fullname;
                GroupNo = groupNo;
                Age = age;
            }

            private static bool IsValidGroupNo(string groupNo)
            {
                // Pattern: one uppercase Latin letter followed by exactly 3 digits
                return Regex.IsMatch(groupNo, @"^[A-Z][0-9]{3}$");
            }

            public override string ToString() => $"{Fullname} - {GroupNo} - Age: {Age}";
        }
    }
}
