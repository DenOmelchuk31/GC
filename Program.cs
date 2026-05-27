namespace Homework13;

using System;

public class Play : IDisposable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    private bool _disposed = false;

    public Play(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
        Console.WriteLine($"Created: {Title}");
    }

    public override string ToString() =>
        $"'{Title}' by {Author}, genre: {Genre}, year: {Year}";

    public void Dispose()
    {
        if (!_disposed)
        {
            Console.WriteLine($"Disposed: {Title}");
            _disposed = true;
        }
    }

    ~Play()
    {
        Console.WriteLine($"Destructor: {Title}");
    }
}

class Program
{
    static void Main()
    {
        Play p1 = new Play("Hamlet", "Shakespeare", "Tragedy", 1601);
        Console.WriteLine(p1);
        p1.Dispose();

        Console.WriteLine();

        using (var p2 = new Play("The Kaidash Family", "Ivan Nechui-Levytskyi", "Social and everyday story", 1878))
        {
            Console.WriteLine(p2);
        }

        Console.WriteLine();

        Play p3 = new Play("Othello", "Shakespeare", "Tragedy", 1603);
        Console.WriteLine(p3);
        p3 = null;

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}