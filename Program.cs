using System;
using System.Collections.Generic;
using System.Text;
using ConsoleTables;

namespace RIS
{
    // TODO: Read from txt file
    // TODO: Init employees, menu (x1) + menu items,  tables (x12)
    // TODO: Init kitchen, UI

    // TODO: Before exit application
    // TODO: Write to txt file
    class Program
    {
        // populate data from json file
        public static List<EmployeeAccount> employees = DataHelper.ReadEmployeesFromJson();
        public static Menu menu = DataHelper.ReadMenuFromJson();
        public static List<Table> tables = DataHelper.ReadTablesFromJson();
        public static Kitchen kitchen = new();

        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Please provide an argument (employee or customer) when running the program.");
                return;
            }

            string mode = args[0].ToLower();

            // testing: sign in ...
            Waiter waiter = new("1", "1", "1");

            // customer
            Customer customer = new("1", "1", "1");

            switch (mode)
            {
                case "waiter":
                    RunWaiterView(waiter);
                    break;

                case "customer":
                    RunCustomerView(customer);
                    break;

                case "kitchen":
                    RunKitchenView(kitchen);
                    break;

                default:
                    Console.WriteLine("Invalid mode. Please specify either 'waiter', 'kitchen' or 'customer'.");
                    break;
            }
        }
        static void RunWaiterView(Waiter waiter)
        {
            // initialize variables
            var title = "Relaxing Koala Hawthorn (Waiter View)";
            var options = new List<string> { "Create Dine In Order", "Create Take Away Order", "View Orders", "View Reservations", "Make a Reservation", "View Tables", "Quit App" };
            bool isQuit = false;

            do
            {
                int selectedOptionIndex = UI.PrintMenu(title, options);
                switch (selectedOptionIndex)
                {
                    // waiter take dine in order
                    case 0:
                        waiter.CreateDineInOrder(menu, tables, kitchen);
                        break;
                    // waiter take away order
                    case 1:
                        waiter.CreateTakeAwayOrder(menu, kitchen);
                        break;
                    // waiter view orders
                    case 2:
                        waiter.ViewOrders(kitchen);
                        break;
                    // waiter view & handle reservations
                    case 3:
                        waiter.ViewReservations(tables);
                        break;
                    // waiter makes a reservation
                    case 4:
                        waiter.CreateReservation(tables);
                        break;   
                    // waiter view tables
                    case 5:
                        waiter.ViewTables(tables);
                        break;
                    // quit the application
                    case 6:
                        isQuit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option selected.");
                        break;
                }
            } while (!isQuit);
        }
        static void RunCustomerView(Customer customer)
        {
            var title = "Relaxing Koala Hawthorn (Customer View)";
            var options = new List<string> { "Take Away", "Delivery", "Make a Reservation", "Quit App" };
            bool isQuit = false;

            do
            {
                int selectedOptionIndex = UI.PrintMenu(title, options);

                switch (selectedOptionIndex)
                {
                    case 0:
                        customer.CreateTakeAwayOrder(menu, kitchen);
                        Console.ReadKey();
                        break;
                    case 1:
                        customer.CreateDeliveryOrder(menu, kitchen);
                        Console.ReadKey();
                        break;
                    case 2:
                        customer.CreateReservation(tables);
                        break;
                    // quit the application
                    case 3:
                        // confirm whether quit app or not
                        Console.WriteLine("Confirm quit the app? [Q]");
                        if (char.ToLower(Console.ReadKey().KeyChar) == 'q')
                        {
                            isQuit = true;
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid option selected.");
                        break;
                }
            } while (!isQuit);
        }
        static void RunKitchenView(Kitchen kitchen)
        {
            // initialize variables
            var title = "Relaxing Koala Hawthorn (Kitchen View)";
            var options = new List<string> { "View Order Details", "Update Order Status", "Quit App" };
            bool isQuit = false;

            do
            {
                // get orders table view to be displayed in kitchen
                ConsoleTable ordersTableView = kitchen.GetOrdersTableView();

                // display kitchen menu options (home)
                int selectedOptionIndex = UI.PrintKitchenMenu(title, options, ordersTableView);

                switch (selectedOptionIndex)
                {
                    case 0:
                        kitchen.ViewOrderDetails();
                        Console.ReadKey();
                        break;
                    case 1:
                        kitchen.UpdateOrderStatus();
                        break;
                    // quit the application
                    case 2:
                        // confirm whether quit app or not
                        Console.WriteLine("Confirm quit the app? [Q]");
                        if (char.ToLower(Console.ReadKey().KeyChar) == 'q')
                        {
                            isQuit = true;
                        }

                        break;
                    default:
                        Console.WriteLine("Invalid option selected.");
                        break;
                }
            } while (!isQuit);
        }
    }
}