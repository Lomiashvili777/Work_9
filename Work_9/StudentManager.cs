using System;
using System.Collections.Generic;
using System.Text;

namespace Work_9
{
    public static class StudentManager
    {
        public static void Run()
        {
            List<string> students = new List<string>();



            for ( int i = 0; i < 5; i++ )
            {
                while (true)
                {
                    Console.Write($"enter the {i + 1}-st students name: ");
                    string name = Console.ReadLine();

                    if (name.Any(char.IsDigit))
                    {
                        Console.WriteLine("Students name cannot be an intiger ");
                        continue;

                    }

                    students.Add(name);
                    break;
                }
            }
            Console.WriteLine("\n Students List: ");

            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine($"\nStudents count: ");

            students.RemoveAt(2);

            Console.WriteLine("\nUpdadet List");

            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
        }
    }

}

