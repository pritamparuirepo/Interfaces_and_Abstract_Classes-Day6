using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Interfaces_and_Abstract_Classes
{
    internal interface IPaymentGateway
    {
        // here we will declae the methods that any payment gateway should implement.
       void pay(decimal amount);
        void refund(decimal amount);
        // Incase or interaface all methodas are abstract by default, so we don't need to use the abstract keyword.
        // interfaces cannot have fields or properties, only methods and events.

        // we can create references to an instanse type , but we cannot create an instance of an interface directly.
    }

    public class PayPalGateway : IPaymentGateway// here we are implementing the IPaymentGateway interface
    {
        public void pay(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} made using PayPal.");
        }
        public void refund(decimal amount)
        {
            Console.WriteLine($"Refund of {amount} processed using PayPal.");
        }
    }
}
