using System;
using System.Collections.Generic;

namespace _16_Day_10
{
    // User-defined delegate
    public delegate string fPtr(Book book);

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("1234","Book1",new string[] { "Ahmed", "Ali" },new DateTime(2018, 1, 1),250m),
                new Book("5673" ,"Book2", new string[] { "Ahmed", "Ali" }, new DateTime(2019, 1, 1), 300m),
                new Book("8902", "Book3",new string[] { "Ahmed", "Ali" }, new DateTime(2016, 1, 1), 150m)   
            };

            //foreach (Book book in books)
            //{
            //    Console.WriteLine(book);
            //}

            Book book1 = new Book("8902", "Book3", new string[] { "Ahmed", "Ali" }, new DateTime(2016, 1, 1), 150m);

            // Delegate tasks: //Process Books based On Method the delegete point to it

            // 1.Use the user-defined fPtr with GetTitle.

            fPtr del1 = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(books, del1);

            // 2.Use the BCL delegate Func<Book, string> with GetPrice.

            Func<Book,string> del2 = BookFunctions.GetPrice;
            LibraryEngine.ProcessBooks(books, del2);

            // 3.Use an anonymous method to return the ISBN.

            del1 = delegate (Book book) { return book.ISBN; };
            Console.WriteLine(del1(book1));

            // 4.Use a lambda expression to return the PublicationDate.

            del2 = b => b.PublicationDate.ToString();
            Console.WriteLine(del2(book1));

           
          
        }
    }
}