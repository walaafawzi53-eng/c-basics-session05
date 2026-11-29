using System;

namespace CSharpAssignment2
{
    enum Genre { Fiction, NonFiction, Science }

    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }

        public void PrintPasswordInsideBook()
        {
            Console.WriteLine($"Password from inside Book: {password}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== C# Assignment 2 ==========\n");

            Book book = new Book();

            // Q1: This direct access does not compile because password is private.
            // Console.WriteLine(book.password);
            // A private field can only be accessed inside its declaring class.
            book.PrintPasswordInsideBook();

            // Q2: internal is accessible from Main in the same assembly.
            Console.WriteLine($"Copies in stock: {book.copiesInStock}");

            // Q3: Set and print the public Title field.
            book.Title = "Clean Code";
            Console.WriteLine($"Book title: {book.Title}");

            // Q4: Assign and print a Genre property.
            book.Genre = Genre.Science;
            Console.WriteLine($"Book genre: {book.Genre}");

            // Q5: Print underlying integer values.
            Console.WriteLine($"Fiction: {(int)Genre.Fiction}");
            Console.WriteLine($"NonFiction: {(int)Genre.NonFiction}");
            Console.WriteLine($"Science: {(int)Genre.Science}");

            // Q6: Cast integer 1 to Genre.
            int genreNumber = 1;
            Genre convertedGenre = (Genre)genreNumber;
            Console.WriteLine(convertedGenre);

            // Q7: Convert enum to string.
            Genre genre = Genre.Fiction;
            string genreText = genre.ToString();
            Console.WriteLine(genreText);

            // Q8: Convert string to enum using Enum.Parse().
            genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);

            // Q9: TryParse handles an invalid enum name.
            genreText = "Mystery";
            if (Enum.TryParse(genreText, out Genre tryParsedGenre) &&
                Enum.IsDefined(typeof(Genre), tryParsedGenre))
                Console.WriteLine(tryParsedGenre);
            else
                Console.WriteLine("Unknown genre");

            Console.WriteLine("\n========== End of Assignment ==========");
        }
    }
}
