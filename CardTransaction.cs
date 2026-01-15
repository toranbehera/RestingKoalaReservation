using System;
namespace RIS
{
    public class CardTransaction : Payment
    {
        // methods
        public bool ProcessPayment(double total)
        {
            // process payment
            (int left, int top) = Console.GetCursorPosition();
            while(total > 0)
            {
                Console.SetCursorPosition(left, top);
                Console.WriteLine("There is still " + total + " dollars left to pay.");
                Console.WriteLine();
                int paying = UI.TakeInt("how much the customer is paying",0);
                if (paying > total)
                {
                    Console.SetCursorPosition(left, top + 1);
                    Console.WriteLine("You cannot pay more than the total amount by card. Please try again.");
                }
                else
                {
                    total -= paying;
                    Console.SetCursorPosition(left, top + 1);
                    Console.WriteLine("\r" + new string(' ', Console.WindowWidth));
                }
                Console.WriteLine();
                Console.Write("\r" + new string(' ', Console.WindowWidth) + "\r");
            }
            Console.WriteLine("Payment successful.");
            Console.ReadKey();
            return true;
        }
    }
}
