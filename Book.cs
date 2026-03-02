using System;

namespace lesson_18;

public class Book
{
    public string NameBook { get; set; }="";
    public string AutorBook { get; set;}="";
    public int Year { get; set;}
    public string Zhanr { get; set; } = "";
    public Book (string nameBook, string autorBook,int year,string zhanr)
    {
        NameBook = nameBook;
        AutorBook = autorBook;
        Year = year;
        Zhanr = zhanr;
    }
    public override string ToString()
    {
        return $"{NameBook} | {AutorBook} | {Year} | {Zhanr}";
    }
}
