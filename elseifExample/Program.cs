using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elseifExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Taking Percentage from and printing grade.
            int grade;
            Console.Write("Enter Percentage :");
            grade = Convert.ToInt32(Console.ReadLine());
            if (grade <= 100)
            {
                if (grade >= 90)
                {
                    Console.WriteLine("Grade : A+");
                }
                else if (grade >= 80)
                {
                    Console.WriteLine("Grade : A");
                }
                else if (grade >= 70)
                {
                    Console.WriteLine("Grade : B");
                }
                else if (grade >= 60)
                {
                    Console.WriteLine("Grade : C");
                }
                else if (grade >= 50)
                {
                    Console.WriteLine("Grade : D");
                }
                else
                {
                    Console.WriteLine("Fail");
                }
            }
            else
            {
                Console.WriteLine("Please Enter precentage 1 to 100 only");
            }
                Console.ReadLine();

        }
    }
}
