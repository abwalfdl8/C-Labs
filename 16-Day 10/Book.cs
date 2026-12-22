using System;

namespace _16_Day_10
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string isbn,string title,string[] authors,DateTime publicationDate,decimal price)     
        {
            ISBN = isbn;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {Title}, " +
                   $"Authors: {string.Join(", ", Authors)}, " +
                   $"Publication Date: {PublicationDate:d}, Price: {Price:C}";
        }

    }

}