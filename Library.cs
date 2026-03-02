using System;

namespace lesson_18;

public class Library 
{
    private List<Book> books= new List<Book>();
    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void RemoveBook(string title)
    {
        var book = books.FirstOrDefault(b =>b.NameBook.ToLower() == title.ToLower());
        if (book != null)
        {
            books.Remove(book);
            System.Console.WriteLine("book is delete");
        }
        else
        {
            System.Console.WriteLine("book is not delete");
        }
    }
    public List<Book> SearchBookByAuthor(string autor)
    {
        var find=books.FindAll(b=>b.AutorBook==autor);
        return find;
    }
    public List<Book> SearchBookByYear(int year)
    {
        var find=books.FindAll(b=>b.Year>year);
        return find;
    }
    public List<Book> SearchBookByGenre(string genre)
    {
        var find=books.FindAll(x=>x.Zhanr==genre);
        return find;
    }
    public int GetBookCount()
    {
        return books.Count();
    }
    public void PrintAllBooks()
    {
        foreach (var book in books)
        {
            System.Console.WriteLine(book);
        }
    }

}
