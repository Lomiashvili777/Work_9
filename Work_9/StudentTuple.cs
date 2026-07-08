using System;
using System.Collections.Generic;
using System.Text;

namespace Work_9
{
    class StudentTuple
    {
        public void Start()
        {
            var student = (Name: "Levan", Age: 18, Average: 95.5);

            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Age: {student.Age}");
            Console.WriteLine($"Average: {student.Average}");

            Console.WriteLine("Student Information Completed.");
        }
    }
}
