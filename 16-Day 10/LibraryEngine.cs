using System;
using System.Collections.Generic;

namespace _16_Day_10
{
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> books, fPtr function)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(function(book));
            }
        }
        public static void ProcessBooks(List<Book> books , Func<Book,string> function)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(function(book));
            }
        }
    }

}