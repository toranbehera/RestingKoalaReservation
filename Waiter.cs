using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using ConsoleTables;

namespace RIS
{
    public class Waiter : EmployeeAccount
    {
        // private list of reservations attribute
        // helps associate each reservation with an index value, which can be used by waiter to easily select a reservation for certain actions 
        private List<Reservation> _reservations = new List<Reservation>();

        // constructor
        public Waiter(string employeeID, string fullName, string password) : base(employeeID, fullName, password)
        {

        }

        // methods
        /// <summary>
        /// method to create dine in order
        /// </summary>
        /// <param name="menu"></param>
        /// <param name="tables"></param>
        /// <param name="kitchen"></param>
        public void CreateDineInOrder(Menu menu, List<Table> tables, Kitchen kitchen)
        {
            // initialize variables
            MealItem mealItem;
            MenuItem? selectedMenuItem;
            Table? occupiedTable = null;
            // check if customer confirms order, set to false initially
            bool confirmOrder = false;

            // table
            int tableNum = UI.TakeInt("table number", 1, tables.Count());

            // check if occupied is not null to proceed
            do
            {
                // get table by table number
                foreach (Table table in tables)
                {
                    if (table.TableNum == tableNum)
                    {
                        occupiedTable = table;
                    }
                }
            } while (occupiedTable == null);

            // Set table to occupied
            occupiedTable.SetTableStatus(TableStatus.Occupied);

            // create new dine in order
            DineIn dineInOrder = new(occupiedTable, kitchen);

            do
            {
                // show menu
                menu.ShowMenu();

                // display instructions
                UI.PrintInstructions();

                // review order
                dineInOrder.ShowOrderDetails();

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
                        dineInOrder.AddMealItem(mealItem);
                        break;
                    // remove meal item
                    case 'r':
                        if (dineInOrder.MealItems.Count() == 0)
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
                        MealItem? selectedMealItem = dineInOrder.GetMealItemByMenuItem(selectedMenuItem);

                        // check if meal item with that menu item exist
                        if (selectedMealItem != null)
                        {
                            // remove a meal item from order
                            dineInOrder.RemoveMealItem(selectedMealItem);
                        }
                        break;
                    // confirm order
                    case 'c':
                        if (dineInOrder.MealItems.Count() == 0)
                        {
                            Console.WriteLine("\u001B[31mNo items in the order. Please add menu item [A].\u001b[0m");
                            break; // Exit the current switch case to allow adding items
                        }
                        // notify kitchen
                        dineInOrder.Notify();

                        // set confirm order to true
                        confirmOrder = true;
                        break;
                    // modify quantity of meal item
                    case 'm':
                        if (dineInOrder.MealItems.Count() == 0)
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
                        selectedMealItem = dineInOrder.GetMealItemByMenuItem(selectedMenuItem);

                        // check if meal item with that menu item exist
                        if (selectedMealItem != null)
                        {
                            int newQuantity = UI.TakeInt("quantity", 1, 99);

                            // remove a meal item from order
                            dineInOrder.UpdateMealItemQuantity(selectedMealItem, newQuantity);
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
        /// method to create takeaway order
        /// </summary>
        /// <param name="menu"></param>
        /// <param name="kitchen"></param>
        public void CreateTakeAwayOrder(Menu menu, Kitchen kitchen)
        {
            // initialize variables
            MealItem mealItem;
            MenuItem? selectedMenuItem;
            string fullname;
            string email;
            string phonenumber;
            // check if customer confirms order, set to false initially
            bool confirmOrder = false;

            // input customer name
            fullname = UI.TakeString("full name");

            // input customer email
            email = UI.TakeEmail();

            // input customer phonenumber
            phonenumber = UI.TakePhonenumber();

            // create customer based on input
            Customer customer = new Customer(fullname, email, phonenumber);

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
            TakeAway takeAwayOrder = new(kitchen, customer, pickupTime);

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
        /// lets waiter create a reservation 
        /// </summary>
        public void CreateReservation(List<Table> tables){

            int numofpax;

            //taking customer details
            string fullname = UI.TakeString("customer's full name");

            string email = UI.TakeEmail(); 

            string phonenumber = UI.TakePhonenumber();

            Customer customer = new Customer(fullname, email, phonenumber);

            numofpax = UI.TakeInt("number of customers (between 1 and 8)", 1, 8);

            DateTime today = DateTime.Now;
            int hour;
            DateTime checkinTime;

            List<Table> checkedTables = [];
            List<Table> filteredTables = [];

            //filtering tables according to if they are available during the entered check in time
            do {
                hour = UI.TakeInt("checkin time (between 9 and 21)", 9, 21);
                checkinTime = today.AddHours(hour - today.Hour);

                checkedTables.Clear();
                filteredTables.Clear();

                foreach (Table t in tables) {
                    bool notFullyReserved = false;
                    checkedTables.Add(t);
                    foreach (Reservation r in t.Reservations) {
                        // filtered table must not be reserved 2 hours before or after the new reservation's check in time
                        if (checkinTime >= r.CheckInTime.AddHours(-1) && checkinTime <= r.CheckInTime.AddHours(2)) {
                            notFullyReserved = true;
                            break;
                        }
                    }
                    if (!notFullyReserved) {
                        filteredTables.Add(t); //add available tables to the list filteredTables
                    }
                }

                //let waiter know that tables are unavailable for a certain time period, if such is the case
                if (filteredTables.Count == 0) {
                    Console.WriteLine("No tables available for this checkin time. Return to menu? [Q]");
                    if (char.ToLower(Console.ReadKey(intercept: true).KeyChar) == 'q') {
                        return;
                    }//let waiter return to previous menu if wanting to quit making reservation at this point
                }

            } while (checkedTables.Count != tables.Count); //checks if all tables have been checked for availability

            Reservation reservation = new(numofpax, checkinTime, customer);

            ViewTables(filteredTables); //shows all available tables to customer

            bool finish = false;
            Table selectedtable = null!;

            // repeat until an appropriate table is selected by waiter
            do{
                int tableindex = UI.TakeInt("Table number");
                
                // check list of tables for the entered table index
                foreach (Table table in filteredTables){
                    if(table.TableNum == tableindex){
                        selectedtable = table;
                        break;
                    }
                }
                if (selectedtable == null){
                    // error message when wrong table index is entered, or if table is reserved for the entered check in time
                    Console.WriteLine("There is no such table/table is unavailable");
                    continue;
                }
                else if (selectedtable.MaxCapacity >= numofpax){
                    // lets table be reserved if it can seat the entered number of customers
                    selectedtable.AddReservation(reservation);
                    _reservations.Add(reservation); // add to private _reservations variable to associate reservation with an index; used in other function(s)
                    ChangeReservationStatusMenu(reservation, selectedtable); // take waiter to reservation status setting menu 
                    finish = true;
                }
                else {
                    Console.WriteLine($"This table cannot seat more than {selectedtable.MaxCapacity} people"); // error message for when the selected table cannot seat the total number of customers
                }
            }while(!finish);
            
        }

        /// <summary>
        /// shows reservation status changing menu to waiter
        /// waiter can pick between four statuses: confirmed, pending, cancelled, checked in
        /// </summary>
        public void ChangeReservationStatusMenu(Reservation reservation, Table table){

            bool finish = false;
            var title = "Relaxing Koala Hawthorn Reservation";
            var options = new List<string> { "Confirmed", "Pending", "Cancelled", "Checked in"}; // list of reservation statuses as options 

            do{
                // show the selected reservation 
                ConsoleTable resTableView = new ConsoleTable("Index", "Reservation ID", "Status", "Table Number", "Check In Time", "Number of People", "Full Name", "Phone Number", "Email");
                reservation.ShowReservation(resTableView, table.TableNum, _reservations.IndexOf(reservation));

                // show the list of reservation status choices and take waiter's input
                int selectedOptionIndex = UI.PrintReservationsMenu(title, options, resTableView);

                switch (selectedOptionIndex)
                {
                    case 0:
                        // if 'Confirmed' is selected
                        reservation.UpdateReservationStatus(ReservationStatus.Confirmed); // change resevation status to Confirmed
                        table.SetTableStatus(TableStatus.Reserved); // change table status to reserved
                        finish = true;
                        break;
                    case 1:
                        reservation.UpdateReservationStatus(ReservationStatus.Pending); // change resevation status to Pending
                        table.SetTableStatus(TableStatus.Reserved); // change table status to reserved
                        finish = true;
                        break;
                    case 2:
                        reservation.UpdateReservationStatus(ReservationStatus.Cancelled); // change resevation status to Cancelled
                        List <Reservation> cancelledreservations = [];

                        foreach(Reservation r in table.Reservations){
                            if(r.ReservationStatus == ReservationStatus.Cancelled){
                                cancelledreservations.Add(r);
                            }
                        }

                        //checking all reservations for this table are cancelled
                        //if so, the table status changes to free
                        if(cancelledreservations.Count == table.Reservations.Count){
                            table.SetTableStatus(TableStatus.Free);
                        }
                        finish = true;
                        break;
                    case 3:
                        reservation.UpdateReservationStatus(ReservationStatus.CheckedIn); // change resevation status to CheckedIn
                        table.SetTableStatus(TableStatus.Occupied); // change table status to Occupied
                        finish = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option selected.");
                        break;
                }
                Console.WriteLine("Reservation status successfully updated");
                Console.ReadKey();
            }while(!finish);
        }

        /// <summary>
        /// takes reservation index input from waiter and lets them change reservation status using the status menu (ChangeReservationStatusMenu)
        /// </summary>
        public void ChangeReservationStatus(List<Table> tables)
        {
            if(IsResEmpty(tables)){
                return;
            }

            bool resFound = false;
            
            do{
                int resIndex = UI.TakeInt("Reservation Index", 0, _reservations.Count-1); // waiter input for reservation index must be more than 0, but less than the highest index in private _reservations list
                Reservation reservation = _reservations[resIndex]; // waiter input is used to find reservation using its index

                if (reservation == null)
                {
                    Console.WriteLine("Reservation not found."); // error message for when reservation is null/could not be found
                    Console.ReadKey();
                }
                else{
                    Table table = FindTable(reservation, tables);
                    ChangeReservationStatusMenu(reservation, table); // show waiter status menu if reservation index entry is valid
                    resFound = true;
                }
            }while(!resFound); // repeat loop if the reservation is not found through the entered reservation index
            
            
        }

        /// <summary>
        /// finds the associated table of a reservation
        /// </summary>
        public Table FindTable(Reservation reservation, List<Table> tables){
            foreach(Table t in tables){
                foreach(Reservation r in t.Reservations){
                    if(r == reservation){
                        return t; // return the table if the reservation is found in that table's list of reservations
                    }
                }
            }
            return null!;
        }

        /// <summary>
        /// Checks if there are no reservations at all; returns true if no reservations, else false
        /// </summary>
        public bool IsResEmpty(List<Table> tables){
            List<Reservation> reservations = [];
            
            // check every table for reservations and add their reservation to the list 'reservations'
            foreach(Table t in tables){
                foreach(Reservation r in t.Reservations){
                    reservations.Add(r); 
                }
            }

            // check if there has been anything added to the reservations list
            if(reservations.Count == 0){
                Console.WriteLine("There are no reservations"); // gives error message if the list is empty, meaning none of the tables have any reservations
                Console.ReadKey();
                return true;
            }
            
            return false;
        }


        /// <summary>
        /// Removes a selected reservation from its table 
        /// </summary>
        public void DeleteReservation(List<Table> tables){
            
            if(IsResEmpty(tables)){
                return;
            }
                
            bool resFound = false;

            do{
                int resIndex = UI.TakeInt("Reservation index", 0, _reservations.Count-1); // waiter input for index value cannot be smaller than 0 or greater than the largest index in the private _reservations list
                Reservation foundReservation = _reservations[resIndex];

                if(foundReservation == null){
                    Console.WriteLine("Reservation index not found"); // error message when wrong index value is entered
                }
                else{
                    Table table = FindTable(foundReservation, tables); // find the table that the reservation is associated with

                    foundReservation.ReservationStatus = ReservationStatus.Cancelled; // change reservation status to cancelled before deleting

                    table.RemoveReservation(foundReservation); // remove reservation from its table
                    _reservations.Remove(foundReservation); // remove reservation from private _reservations list

                    Console.WriteLine("Reservation succesfully deleted"); // give waiter a success message for confirmation
                    resFound = true;
                }
                Console.ReadKey();
            }while(!resFound); // repeat until a correct reservation index is entered by the waiter  
            
        }

        /// <summary>
        /// show tables in console table format
        /// </summary>
        public void ViewTables(List<Table> tables)
        {
            ConsoleTable detailsTable = new ConsoleTable("Table Number","Table Status", "Number of People");

            foreach (Table table in tables){
                table.GetTabTableView(detailsTable);
            }
            detailsTable.Write(Format.MarkDown);
            Console.ReadKey();
        }

        //view reservations in console table format
        public ConsoleTable GetReservationsTableView(List<Table> tables){

            ConsoleTable resTableView = new ConsoleTable("Index", "Reservation ID", "Reservation Status", "Table Number", "Checkin Time", "Number of People", "Customer name", "Phone number", "Email");
            int idx = 0;

            foreach (Table t in tables){
                if(t.Reservations.Count > 0){
                    foreach(Reservation r in t.Reservations){
                        r.ShowReservation(resTableView, t.TableNum, idx);
                        idx++;
                    }
                } 
            } 

            return resTableView;
        }

        /// <summary>
        /// view reservations with their details
        /// let waiter pick from a selection of reservation actions
        /// </summary>
        public void ViewReservations(List<Table> tables)
        {
            // check if the list of tables are empty
            if(IsResEmpty(tables)){
                return;
            }

            ConsoleTable resTableView = GetReservationsTableView(tables);

            var title = "Relaxing Koala Hawthorn (Reservations)";

            // show waiter a menu of all actions they could take on reservations
            var options = new List<string> {"Change Reservation Status","Delete Reservation","Quit"};


            int selectedOptionIndex = UI.PrintReservationsMenu(title, options, resTableView);
            
            switch(selectedOptionIndex){
                case 0:

                    ChangeReservationStatus(tables);
                    break; 
                case 1:
                    DeleteReservation(tables);
                    break;
                case 2:
                    return;
                default:
                    Console.WriteLine("Invalid option selected");
                    break;

            }
        }

        /// <summary>
        /// view all active orders information
        /// </summary>
        public void ViewOrders(Kitchen kitchen)
        {
            // initialize variables
            var title = "Relaxing Koala Hawthorn Orders";
            var options = new List<string> { "View Order Details", "Update Order Status", "Make Payment", "Cancel Order", "Back" };
            bool isBack = false;
            int numOfOrders = kitchen.Orders.Count();

            // if no orders quit
            if (numOfOrders == 0)
            {
                Console.WriteLine("No order available");
                Console.ReadKey();
                return;
            }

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
                    case 2:
                        // make payment logic here
                        BeginPayment(kitchen.getOrder());
                        break;
                    case 3:
                        kitchen.CancelOrder();
                        break;
                    case 4:
                        isBack = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option selected.");
                        break;
                }
            } while (!isBack);
        }

        public void BeginPayment(Order order)
        {
            order.ShowOrderDetails();
            var options = new List<string> { "Card", "Cash" };
            int method = UI.PrintMenu("Payment options", options);
            order.ProcessPayment(method);

        }
    }
}