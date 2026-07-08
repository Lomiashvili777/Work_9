using System;
using System.Collections.Generic;
using System.Text;

namespace Work_9
{
    class BooksStack
    {
        public void Start()
        {
            Stack<string> books = new Stack<string>();

            books.Push("C#");
            books.Push("SQL");
            books.Push("Java");
            books.Push("Python");

            Console.WriteLine($"Top book: {books.Peek()}");

            books.Pop();

            Console.WriteLine($"Top book: {books.Peek()}");

            Console.WriteLine($"Books left: {books.Count}");
        }
    }
}
