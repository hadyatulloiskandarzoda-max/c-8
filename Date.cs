using System;

namespace task;

public class Date
{
     private int day{get; set;}
     private int month{get; set;}
    private int year{get; set;}
    public  int Day{get; set;}
    public  int Month{get; set;}
    public int Year{get; set;}

      public Date()
    {
        day=1;
        month=1;
        year=2008;
    }
          public Date(int day)
    {
        this.day=day;
        month=1;
        year=2008;
    }
           public Date(int day, int month )
    {
        this.day=day;
        this.month=month;
        year=2008;
    }
              public Date(int day, int month, int year )
    {
        this.day=day;
        this.month=month;
        this.year=year;
    }
    public void SetDate(int day, int month, int year )
    {
         this.day=day;
        this.month=month;
        this.year=year;
    }
     public int  GetDay()
    {
        return day;
    }
    
    public int GetMonth()
    {
        return month;
    }
    public int GetYear()
    {
        return year;
    }
      public override  string ToString()
    {
   return $"{day:D2}/{month:D2}/{year:D4}";

    }
}
