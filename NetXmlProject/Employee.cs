using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetXmlProject
{
    public enum Gender
    {
        Male,
        Female
    }
    public class Employee
    {
        public string Name { get; set; } = null!;
        public Gender Gender {  get; set; }
        public DateTime BirthDate { get; set; }
        public string? Position { get; set; }
        public decimal Salary { get; set; }
        public override string ToString()
        {
            return $"Name: {Name}, " +
                $"Gender: {Gender.GetName(typeof(Gender), this.Gender)}" +
                $"Birth Date: {BirthDate.ToShortDateString()}, " +
                $"Position: {Position}, " +
                $"Salary: {Salary}";
        }

        public static List<Employee> Employees()
        {
            var employees = new List<Employee>()
            {
                new()
                {
                    Name = "Henry",
                    BirthDate = new DateTime(2002, 4, 21),
                    Gender = Gender.Male,
                    Position = "Buhgalter",
                    Salary = 110000M
                },
                new()
                {
                    Name = "Donny",
                    BirthDate = new DateTime(1997, 8, 11),
                    Gender = Gender.Male,
                    Position = "Driver",
                    Salary = 90000M
                },
                new()
                {
                    Name = "Penny",
                    BirthDate = new DateTime(2001, 11, 4),
                    Gender = Gender.Female,
                    Position = "Manager",
                    Salary = 100000M
                },
            };

            return employees;
        }
    }
}
