using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplicitInterface_or_NormalInterfaceExample
{
    internal class SavingsAccount : IAccounts
    {
        public void OpenAccount(int accno, string accname, double accbal)
        {
            double bal = accbal;
            if (bal >= 1000)//>=  we called this one as "Greater Than equal to".
            {//<= we called this one as "LessThan equal to".
                Console.WriteLine("your account is reated and details are:");
                Console.WriteLine("your account number is:" + accno);
                Console.WriteLine("your account name is :" + accname);
                Console.WriteLine("your currenet balance is:" + bal);
            }
            else
            {
                Console.WriteLine("sorry We cannot create account with min 1000 balance");
            }

        }
    }
}
