using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Interfaces_and_Abstract_Classes
{
    abstract internal class Payment
    {
       // defininig class members like properties and methods specialily one abstract method.
               public string PaymentId { get; set; }
      public abstract void MakePayment(decimal amount);
        //here we are not defining the body of the method, just the signature.

        public void GenerateReceipt()
        {
            Console.WriteLine($"Receipt generated for using {PaymentId}");
        }
    }
}
