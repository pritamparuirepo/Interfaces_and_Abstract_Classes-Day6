using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Interfaces_and_Abstract_Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Getting started with Interfaces and Abstract Classes!");

            // makesound class which with predefined methods which can be derived in child classes
            // step 1: Create an abstract class
            // step 2:  create an interface
            // step 3: implement the abstract class and interfacd in a derived class ( why? because abstract classes cannot be instantiated directly)
            // step 4: create an instance of the derived class and call the methods.

            Console.WriteLine("here is an astract class Demo");
            Payment payment = new CreditCardPayment(); // creating an instance of the derived class
            payment.MakePayment(100.50m); // calling the abstract method implemented in the derived class
            payment.GenerateReceipt(); // calling the non-abstract method from the abstract class


            Console.WriteLine("Implementing an interface Demo");
            IPaymentGateway paymentGateway = new PayPalGateway(); // creating an instance of the class that implements the interface
            paymentGateway.pay(200.75m); // calling the method from the
            paymentGateway.refund(50.00m); // calling the refund method from the interface
        }
    }
    // creating an derived class which inherits from the abstract class Payment
    class CreditCardPayment : Payment// clases are derived from abstract classs payment
    {
        public override void MakePayment(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} made using Credit Card with ID: {PaymentId}");
            PaymentId = Guid.NewGuid().ToString();// generating a unique payment Id
            //guid is a globally unique identifier example: "d9b1f8e4-6c3a-4d5b-8c1f-9e2d3f4b5a6b"
        }
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing payment of {amount} using Credit Card with ID: {PaymentId}");
        }
    }

}
