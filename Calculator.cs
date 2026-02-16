using System;

namespace task;

public class Calculator
{
       double FirstNumber;
       double SecondNumber;

   public Calculator()
    {
        
    }

       public Calculator(double firstnum, double secondnum )
       {
             this. FirstNumber = firstnum;
             this. SecondNumber = secondnum;
       }

       public double Sum()
    {
        return FirstNumber + SecondNumber;
    }
         public double Subtract()
    {
        return FirstNumber - SecondNumber;
    }
          public double Multiplication()
    {
        return FirstNumber * SecondNumber;
    }
            public double  Division()
    {
        return FirstNumber / SecondNumber;
    }

}
