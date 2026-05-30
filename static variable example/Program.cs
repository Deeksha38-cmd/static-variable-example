using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_variable_example
{
    class Student
    {
        int id;
        string name;
        static string SchoolName = "Triveni";
        public void Details()
        {
            id = 1;
            name = "Raani";
          //  SchoolName = "Navodaya";
            Console.WriteLine("Student id is "+id);
            Console.WriteLine("Student name is " + name);
            Console.WriteLine("Student SchoolName is " + SchoolName);
        }
        public void Display(int id, string name)
        {
            this.id = id;
            this.name = name;
            Console.WriteLine("Student id is " + id);
            Console.WriteLine("Student name is " + name);
            Console.WriteLine("Student SchoolName is " + SchoolName);
        }
       
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj = new Student();
            obj.Details();
            obj.Display(2, "Ram");

        }
    }
}
