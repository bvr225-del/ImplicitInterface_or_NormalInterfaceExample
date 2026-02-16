using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplicitInterface_or_NormalInterfaceExample
{
    internal interface IAccounts
    {
        void OpenAccount(int accno, string accname, double accbal);//this is one abstract method
    }
}
