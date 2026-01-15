using System;
using System.Collections.Generic;
using ConsoleTables;
using Newtonsoft.Json;

namespace RIS
{
    public class TakeAway : Order
    {
        // attributes
        private Customer _customer;
        public Customer Customer
        {
            get
            {
                return _customer;
            }
        }
        private DateTime _pickupTime;
        public DateTime PickupTime
        {
            get
            {
                return _pickupTime;
            }
        }

        // constructor
        public TakeAway(Kitchen kitchen, Customer customer, DateTime pickupTime) : base(kitchen)
        {
            OrderType = OrderType.TakeAway;
            _customer = customer;
            _pickupTime = pickupTime;
        }

        // constructor for deserialization
        public TakeAway(string orderID, List<MealItem> mealItems, double totalAmount, OrderType orderType, OrderStatus orderStatus, DateTime orderPlacedTime, Customer customer, DateTime pickupTime, Kitchen kitchen)
            : base(orderID, mealItems, totalAmount, orderType, orderStatus, orderPlacedTime, kitchen)
        {
            _customer = customer;
            _pickupTime = pickupTime;
        }

        // methods
        /// <summary>
        /// method to generate order id. Take away order id will start with TA
        /// </summary>
        /// <returns></returns>
        public override string GenerateOrderID()
        {
            string prefix = "TA";
            string placedTime = OrderPlacedTime.ToString("MMddyyyyHHmmssff");

            string orderID = prefix + placedTime;
            return orderID;
        }
        /// <summary>
        /// method to show order details. Take Away order details include pickup time and customer details
        /// </summary>
        public override void ShowOrderDetails()
        {
            // initialize variables
            int menuItemID;
            string title;
            int quantity;
            double price;

            Console.WriteLine();
            Console.WriteLine($"\u001b[33mOrder: {OrderID}\u001b[0m");
            Console.WriteLine($"\u001b[33mType: {OrderType}\u001b[0m");
            Console.WriteLine($"\u001b[33mStatus: {OrderStatus}\u001b[0m");
            Console.WriteLine($"\u001b[33mPickup Time: {_pickupTime}\u001b[0m");

            _customer.ShowCustomerDetails();

            ConsoleTable detailsTable = new ConsoleTable("Menu Item ID", "Menu Title", "Quantity", "Price");

            foreach (MealItem mealItem in MealItems)
            {
                menuItemID = mealItem.MenuItem.MenuItemID;
                title = mealItem.MenuItem.Title;
                quantity = mealItem.Quantity;
                price = mealItem.MenuItem.Price;

                detailsTable.AddRow(menuItemID, title, quantity, price);
            }
            detailsTable.Write(Format.MarkDown);

            Console.WriteLine($"\u001b[32mTotal amount: {TotalAmount}\u001b[0m");
        }
    }
}