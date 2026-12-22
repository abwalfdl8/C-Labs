namespace _16_Day_10
{
    public class BookFunctions
    {
        public static string GetTitle(Book book)
        {
            return book.Title;
        }
        public static string GetAuthors(Book book)
        {
            return string.Join(", ", book.Authors);
        }

        public static string GetPrice(Book book)
        {
            return book.Price.ToString("C");
        }
    }
}