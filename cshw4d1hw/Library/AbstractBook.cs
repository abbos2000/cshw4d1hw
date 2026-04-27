using System;

namespace cshw4d1hw.Library;
public abstract class AbstractBook : IRedable
{
    public string? Title{get;set;}
    public string? Author{get;set;}
    public void SetTitle(string title)
    {
        Title = title;
    }
    public void SetAuthor(string author)
    {
        Author = author;
    }
    public void Read()
    {
        Console.WriteLine("Reading book...");
    }
}
