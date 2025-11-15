using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Virtual_Override_Abstract
{
    class DoctorService
    {
        public Doctor[] doctors;

        public DoctorService(Doctor[] doctors)
        {
            this.doctors = doctors;
        }

        public Doctor[] GetAll()
        {
            return doctors;
        }

        public Doctor SearchByFullName(string fullname)
        {
            for (int i = 0; i < doctors.Length; i++)
            {
                if (doctors[i].FullName.ToLower() == fullname.ToLower())
                {
                    return doctors[i];
                }
            }
            return null;
        }
       
    public Doctor[] SortByAge()
        {
            Doctor[] sorted = (Doctor[])doctors.Clone();

            for (int i = 0; i < sorted.Length - 1; i++)
            {
                for (int j = i + 1; j < sorted.Length; j++)
                {
                    if (sorted[i].Age > sorted[j].Age)
                    {
                        Doctor temp = sorted[i];
                        sorted[i] = sorted[j];
                        sorted[j] = temp;
                    }
                }
            }

            return sorted;
        }

        public double GetAverageByAge()
        {
            int total = 0;

            for (int i = 0; i < doctors.Length; i++)
            {
                total += doctors[i].Age;
            }

            return (double)total / doctors.Length;
        }


    }
}
