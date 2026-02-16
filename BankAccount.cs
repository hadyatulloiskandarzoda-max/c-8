using System;

namespace task;

public class  BankAccount
{
    private int Acoount{get; set;}
    private decimal Balance{get; set;}
    public  string  OwnerName{get; set;}
    private bool isFrozen{get; set;}

      public  BankAccount(int acoount, decimal balance,string ownername)
    {
        Acoount=acoount;
        Balance=balance;
        OwnerName=ownername;
        
    }
    public void Deposit( decimal amount)
    {
        if(isFrozen)
        {
            
        }
        
    }
}
