using System;
using System.Collections.Generic;
using ConsoleTables;
using Newtonsoft.Json;

namespace RIS
{
    public class Delivery : Order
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
        private DateTime _deliveryTime;
        public DateTime DeliveryTime
        {
            get
            {
                return _deliveryTime;
            }
        }
        private string _address = null!;
        public string Address
        {
            get
            {
                return _address;
            }
        }

        // constructor
        public Delivery(Kitchen kitchen, Customer customer, DateTime deliveryTime, string address) : base(kitchen)
        {
            OrderType = OrderType.Delivery;
            _customer = customer;
            _deliveryTime = deliveryTime;
            _address = address;
        }

        // constructor for deserialization
        public Delivery(string orderID, List<MealItem> mealItems, double totalAmount, OrderType orderType, OrderStatus orderStatus, DateTime orderPlacedTime, Customer customer, DateTime deliveryTime, string address, Kitchen kitchen)
            : base(orderID, mealItems, totalAmount, orderType, orderStatus, orderPlacedTime, kitchen)
        {
            _customer = customer;
            _deliveryTime = deliveryTime;
            _address = address;
        }


        // methods
        /// <summary>
        /// Order ID generation, delivery order id will start with DE
        /// </summary>
        /// <returns></returns>
        public override string GenerateOrderID()
        {
            string prefix = "DE";
            string placedTime = OrderPlacedTime.ToString("MMddyyyyHHmmssff");

            string orderID = prefix + placedTime;
            return orderID;
        }
        /// <summary>
        /// method to show order details, delivery order will show address and customer details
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
            Console.WriteLine($"\u001b[33mDelivery Time: {_deliveryTime}\u001b[0m");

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