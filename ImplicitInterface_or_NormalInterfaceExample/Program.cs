using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplicitInterface_or_NormalInterfaceExample
{
    internal class Program
    {
        static void Main(string[] args)
        {//======================================================================
            CurrentAccount currentAccountobj=new CurrentAccount();
            currentAccountobj.OpenAccount(100, "raju", 500);
            SavingsAccount savingsAccountobj=new SavingsAccount();
            savingsAccountobj.OpenAccount(111, "kiran", 500);
            // =====================================================================

            IAccounts currentAcccountobj = new CurrentAccount();
            currentAcccountobj.OpenAccount(100, "raju", 500);

            IAccounts savingAccountobj = new SavingsAccount();
            savingsAccountobj.OpenAccount(111, "kiran", 500);

            Console.ReadLine();
        }
    }
}
/*
 * output:
 * your account is created and details are like below:
your account number is :100
your account name is :raju
your curret balance is:500
sorry We cannot create account with min 1000 balance
your account is created and details are like below:
your account number is :100
your account name is :raju
your curret balance is:500
sorry We cannot create account with min 1000 balance
*/