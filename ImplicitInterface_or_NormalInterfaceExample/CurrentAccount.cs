using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplicitInterface_or_NormalInterfaceExample
{
    internal class CurrentAccount : IAccounts
    {
        public void OpenAccount(int accno, string accname, double accbal)
        {//method parameters we can can method variables or local variables.life time of these variables is within method exceution only.
            double bal = accbal;
            Console.WriteLine("your account is created and details are like below:");
            Console.WriteLine("your account number is :" + accno);
            Console.WriteLine("your account name is :" + accname);
            Console.WriteLine("your curret balance is:" + bal);

        }
    }
}
