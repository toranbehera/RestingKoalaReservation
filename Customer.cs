
using System.Runtime.InteropServices;
using ConsoleTables;

namespace RIS
{
    public class Customer
    {
        // attributes
        private string _email = "";
        public string Email
        {
            get
            {
                return _email;
            }
        }
        private string _fullname = "";
        public string Fullname
        {
            get
            {
                return _fullname;
            }
        }
        private string _phonenumber = "";
        public string Phonenumber
        {
            get
            {
                return _phonenumber;
            }
        }

        // constructor
        public Customer(string fullname, string email, string phonenumber)
        {
            _fullname = fullname;
            _email = email;
            _phonenumber = phonenumber;
        }

        // methods
        /// <summary>
        /// customer create take away order
        /// </summary>
        /// <param name="menu">menu for customer to select menu item</param>
        /// <param name="kitchen">kitchen which prepares for take away order</param>
        public void CreateTakeAwayOrder(Menu menu, Kitchen kitchen)
        {
            // initialize variables
            MealItem mealItem;
            MenuItem? selectedMenuItem;
            // check if customer confirms order, set to false initially
            bool confirmOrder = false;

            // input customer name
            _fullname = UI.TakeString("full name");

            // input customer email
            _email = UI.TakeEmail();

            // input customer phonenumber
            _phonenumber = UI.TakePhonenumber();

            // input pickup time
            DateTime today = DateTime.Now;
            int pickupHour;
            DateTime pickupTime = DateTime.MinValue;
            bool isValid;

            do
            {
                pickupHour = UI.TakeInt("pickup time (between 9 and 21)");

                isValid = pickupHour >= 9 && pickupHour <= 24 && pickupHour - today.Hour > 0;

                // validate if the pickup time is valid or not
                if (isValid)
                {
                    pickupTime = today.AddHours(pickupHour - today.Hour);
                }
            } while (!isValid);

            // create new take away order
            TakeAway takeAwayOrder = new(kitchen, this, pickupTime);

            do
            {
                // show menu
                menu.ShowMenu();

                // display instructions
                UI.PrintInstructions();

                // review order
                takeAwayOrder.ShowOrderDetails();

                // take input
                switch (char.ToLower(Console.ReadKey(intercept: true).KeyChar))
                {
                    // add meal item
                    case 'a':
                        // get menu item by id
                        do
                        {
                            // receive menu item id ordered
                            int menuItemID = UI.TakeInt("menu item");

                            selectedMenuItem = menu.GetMenuItemByID(menuItemID);
                        } while (selectedMenuItem == null);


                        int quantity = UI.TakeInt("quantity", 1, 99);

                        // create a new meal item from input
                        mealItem = new MealItem(selectedMenuItem, quantity);

                        // add meal item to order
                        takeAwayOrder.AddMealItem(mealItem);
                        break;
                    // remove meal item
                    case 'r':
                        if (takeAwayOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // get id of menu item to be deleted
                        do
                        {
                            // receive menu item index ordered
                            int menuItemID = UI.TakeInt("menu item");

                            selectedMenuItem = menu.GetMenuItemByID(menuItemID);
                        } while (selectedMenuItem == null);

                        // get meal item by selected menu item
                        MealItem? selectedMealItem = takeAwayOrder.GetMealItemByMenuItem(selectedMenuItem);

                        // check if meal item with that menu item exist
                        if (selectedMealItem != null)
                        {
                            // remove a meal item from order
                            takeAwayOrder.RemoveMealItem(selectedMealItem);
                        }
                        break;
                    // confirm order
                    case 'c':
                        if (takeAwayOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // payment - demo feature
                        bool isPaid = UI.TakeString("Make payment? [Y]").ToLower() == "y";

                        // update order status based on payment made or not
                        if (isPaid)
                        {
                            Console.WriteLine("Payment successful");
                            // notify kitchen to change order status & start preparing order
                            // email?
                            takeAwayOrder.Notify();
                        }
                        else
                        {
                            // cancel order order if unpaid
                            takeAwayOrder.UpdateOrderStatus(OrderStatus.Cancelled);
                        }

                        // set confirm order to true
                        confirmOrder = true;
                        break;
                    // modify quantity of meal item
                    case 'm':
                        if (takeAwayOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // get id of menu item to be modified
                        do
                        {
                            // receive menu item index ordered
                            int menuItemID = UI.TakeInt("menu item");

                            selectedMenuItem = menu.GetMenuItemByID(menuItemID);
                        } while (selectedMenuItem == null);

                        // get meal item by selected menu item
                        selectedMealItem = takeAwayOrder.GetMealItemByMenuItem(selectedMenuItem);

                        // check if meal item with that menu item exist
                        if (selectedMealItem != null)
                        {
                            int newQuantity = UI.TakeInt("quantity", 1, 99);

                            // remove a meal item from order
                            takeAwayOrder.UpdateMealItemQuantity(selectedMealItem, newQuantity);
                        }
                        break;
                    // cancel order
                    case 'q':
                        // ...
                        break;
                    default:
                        break;
                }
            } while (!confirmOrder);
        }
        /// <summary>
        /// customer create delivery order
        /// </summary>
        /// <param name="menu">menu for customer to select menu item</param>
        /// <param name="kitchen">kitchen which prepares for delivery order</param>
        public void CreateDeliveryOrder(Menu menu, Kitchen kitchen)
        {
            // initialize variables
            MealItem mealItem;
            MenuItem? selectedMenuItem;
            string deliveryAddress;
            // check if customer confirms order, set to false initially
            bool confirmOrder = false;

            // input customer name
            _fullname = UI.TakeString("full name");

            // input customer email
            _email = UI.TakeEmail();

            // input customer phonenumber
            _phonenumber = UI.TakePhonenumber();

            // input delivery address
            deliveryAddress = UI.TakeString("address");

            // input delivery time
            DateTime today = DateTime.Now;
            int deliveryHour;
            DateTime deliveryTime = DateTime.MinValue;
            bool isValid;

            do
            {
                deliveryHour = UI.TakeInt("delivery time (between 9 and 21)");

                isValid = deliveryHour >= 9 && deliveryHour <= 44 && deliveryHour - today.Hour > 1;

                // validate if the pickup time is valid or not
                if (isValid)
                {
                    deliveryTime = today.AddHours(deliveryHour - today.Hour);
                }
            } while (!isValid);

            // create new delivery order
            Delivery deliveryOrder = new(kitchen, this, deliveryTime, deliveryAddress);

            do
            {
                // show menu
                menu.ShowMenu();

                // display instructions
                UI.PrintInstructions();

                // review order
                deliveryOrder.ShowOrderDetails();

                // take input
                switch (char.ToLower(Console.ReadKey(intercept: true).KeyChar))
                {
                    // add meal item
                    case 'a':
                        // get menu item by id
                        do
                        {
                            // receive menu item id ordered
                            int menuItemID = UI.TakeInt("menu item");

                            selectedMenuItem = menu.GetMenuItemByID(menuItemID);
                        } while (selectedMenuItem == null);

                        int quantity = UI.TakeInt("quantity", 1, 99);

                        // create a new meal item from input
                        mealItem = new MealItem(selectedMenuItem, quantity);

                        // add meal item to order
                        deliveryOrder.AddMealItem(mealItem);
                        break;
                    // remove meal item
                    case 'r':
                        if (deliveryOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // get id of menu item to be deleted
                        do
                        {
                            // receive menu item index ordered
                            int menuItemID = UI.TakeInt("menu item");

                            selectedMenuItem = menu.GetMenuItemByID(menuItemID);
                        } while (selectedMenuItem == null);

                        // get meal item by selected menu item
                        MealItem? selectedMealItem = deliveryOrder.GetMealItemByMenuItem(selectedMenuItem);

                        // check if meal item with that menu item exist
                        if (selectedMealItem != null)
                        {
                            // remove a meal item from order
                            deliveryOrder.RemoveMealItem(selectedMealItem);
                        }
                        break;
                    // confirm order
                    case 'c':
                        if (deliveryOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // payment - demo feature
                        bool isPaid = UI.TakeString("Make payment? [Y]").ToLower() == "y";

                        // update order status based on payment made or not
                        if (isPaid)
                        {
                            Console.WriteLine("Payment successful");
                            // notify kitchen to change order status & start preparing order
                            // email?
                            deliveryOrder.Notify();
                        }
                        else
                        {
                            // cancel order order if unpaid
                            deliveryOrder.UpdateOrderStatus(OrderStatus.Cancelled);
                        }

                        // set confirm order to true
                        confirmOrder = true;
                        break;
                    // modify quantity of meal item
                    case 'm':
                        if (deliveryOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // get id of menu item to be modified
                        do
                        {
                            // receive menu item index ordered
                            int menuItemID = UI.TakeInt("menu item");

                            selectedMenuItem = menu.GetMenuItemByID(menuItemID);
                        } while (selectedMenuItem == null);

                        // get meal item by selected menu item
                        selectedMealItem = deliveryOrder.GetMealItemByMenuItem(selectedMenuItem);

                        // check if meal item with that menu item exist
                        if (selectedMealItem != null)
                        {
                            int newQuantity = UI.TakeInt("quantity", 1, 99);

                            // remove a meal item from order
                            deliveryOrder.UpdateMealItemQuantity(selectedMealItem, newQuantity);
                        }
                        break;
                    // cancel order
                    case 'q':
                        // ...
                        break;
                    default:
                        break;
                }
            } while (!confirmOrder);
        }
        public void CreateReservation(List<Table> tables){

            DateTime today = DateTime.Now;
            int hour;
            DateTime checkinTime;

            //take in customer details
            hour = UI.TakeInt("checkin time (between 9 and 21)", 9, 21);

            checkinTime = today.AddHours(hour - today.Hour);

            string _fullname = UI.TakeString("Enter customer's full name");

            string _email = UI.TakeEmail();

            string _phonenumber = UI.TakePhonenumber();

            int numofpax = UI.TakeInt("number of people (between 1 and 8)", 1, 8);

            Reservation reservation = new(numofpax, checkinTime, this);

            List <Table> suitabletables = [];

            //automatically assign customer a suitable table
            foreach (Table table in tables){
                if(table.MaxCapacity >= numofpax){
                    if(table.TableStatus == TableStatus.Free){
                        suitabletables.Add(table);
                    }
                    else{
                        List<Reservation> reservationlist = new List<Reservation>();

                        foreach(Reservation r in table.Reservations){
                            //makes sure that all reservation check in times are two hours apart
                            if (reservation.CheckInTime >= r.CheckInTime.AddHours(2) || reservation.CheckInTime <= r.CheckInTime.AddHours(-1)){
                                reservationlist.Add(reservation);
                            }  
                        }

                        if(reservationlist.Count == table.Reservations.Count)
                        {
                            suitabletables.Add(table);
                        }
                    }
                }
            }
            if(suitabletables.Any()){
                //order tables from lowest to highest max capacity so that the customer receives the most suitable table
                //retains bigger tables for larger numbers of customers
                Table besttable = suitabletables.OrderBy(c => c.MaxCapacity).First();
                int index = tables.IndexOf(besttable);

                reservation.UpdateReservationStatus(ReservationStatus.Confirmed);

                tables[index].AddReservation(reservation);

                ConsoleTable resReceipt = ReservationReceipt(tables[index], reservation);
                Console.WriteLine("");
                resReceipt.Write(Format.MarkDown);
            }
            else{
                Console.WriteLine("There are no tables available for reservation for you at the moment");
            }
            Console.ReadKey(); 
        }

        //generates a reservation receipt for the customer's reference, with table number, reservation ID, check in time
        //customer can show this to the waiter upon arrival if required
        public ConsoleTable ReservationReceipt(Table table, Reservation reservation){
            ConsoleTable resReceipt = new ConsoleTable("Table Number", "Reservation ID", "Check In Time");

            resReceipt.AddRow(table.TableNum, reservation.ReservationID, reservation.CheckInTime);

            return resReceipt;

        }
        /// <summary>
        /// show customer details
        /// </summary>
        public void ShowCustomerDetails()
        {
            Console.WriteLine();
            Console.WriteLine($"\u001b[35mCustomer Name: {_fullname}\u001b[0m");
            Console.WriteLine($"\u001b[35mPhonenumber: {_phonenumber}\u001b[0m");
            Console.WriteLine($"\u001b[35mEmail: {_email}\u001b[0m");
        }
    }
}