using System;
using System.Collections.Generic;
using System.Text;

namespace Work_9
{
    class StudentsDatabase
    {
        public static void Run()
        {
            Dictionary<int, string> students = new Dictionary<int, string>();

            students.Add(11, "leo");
            students.Add(12, "Nika");
            students.Add(13, "barbare");
            students.Add(14, "stafilo");

            Console.WriteLine("Students: ");

            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            }

            Console.Write("\nEnter Students ID: ");
            int id;

            while (true)
            {
                Console.Write("Enter student ID: ");

                if (int.TryParse(Console.ReadLine(), out id))
                {
                    break;
                }

                Console.WriteLine("Please enter only a number.");
            }

            if (students.ContainsKey(id))
            {
                Console.WriteLine($"Student: {students[id]}");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
    }
}
