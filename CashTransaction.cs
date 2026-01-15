using System;
namespace RIS
{
    public class CashTransaction : Payment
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
                total -= UI.TakeInt("how much did the customer pay",0);
                Console.SetCursorPosition(0, Console.CursorTop -1);
                Console.Write("\r" + new string(' ', Console.WindowWidth) + "\r");
            }
            if (total < 0)
            {
                Console.WriteLine("Return the customer the change of " + Math.Abs(total) + " dollars.");
            }
            Console.WriteLine("Payment successful.");
            Console.ReadKey();
            return true;
        }
    }
}
