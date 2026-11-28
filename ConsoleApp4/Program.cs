using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    // Q1
    private string password = "secret";

    // Q2
    internal int copiesInStock = 5;

    // Q3
    public string Title;

    // Q4
    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        // Q1
        // Console.WriteLine(book.password);

        // Q2
        Console.WriteLine(book.copiesInStock);

        // Q3
        book.Title = "Clean Code";
        Console.WriteLine(book.Title);

        // Q4
        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        // Q5
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        // Q6
        int genreNumber = 1;
        Genre convertedGenre = (Genre)genreNumber;
        Console.WriteLine(convertedGenre);

        // Q7
        Genre genre = Genre.Fiction;
        string genreString = genre.ToString();
        Console.WriteLine(genreString);

        // Q8
        string genreText = "Science";
        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine(parsedGenre);

        // Q9
        string invalidGenreText = "Mystery";

        if (Enum.TryParse(invalidGenreText, out Genre result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}