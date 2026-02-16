using System;

namespace task;

public class Book
{
     public string Title { get; set; }
     public string Author { get; set; }
    public int  Year { get; set; }
   

      public Book()
    {
        
    }

    public Book(string title, string author,int year)
    {
        Title = title;
        Author = author;
        Year = year;
       
    }
     public void GetInfo()
        {
            Console.WriteLine($"Title: Агар ҷавонӣ медонист…,Муаллиф:{Title},Соли нашр: {Year} ");
        }
  public bool IsPublishedRecently()
    {
        if (Year > 2010)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
   
       
    }




