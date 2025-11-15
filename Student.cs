using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Student
{
    public int Point { get; set; }

    public Student(string name, string surname, int age, int point)
        : base(name, surname, age)
    {
        if (point < 0 || point > 100)
            throw new Exception("Point 0-100 aralığında olmalıdır!");

        Point = point;
    }
}
