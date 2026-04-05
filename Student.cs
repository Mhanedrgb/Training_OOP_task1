using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask1
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public StudentLevel Level { get; set; }
        public Address Address { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine($"Address: {Address.City}, {Address.Street}, {Address.ZipCode}");
        }

        public void UpdateLevel(StudentLevel newLevel)
        {
            Level = newLevel;
        }
    }
}
