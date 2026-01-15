using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ConsoleTables;

namespace RIS
{
    public class DineIn : Order
    {
        // attributes
        private Table _table = null!;
        public Table Table
        {
            get
            {
                return _table;
            }
        }

        // constructor
        public DineIn(Table table, Kitchen kitchen) : base(kitchen)
        {
            OrderType = OrderType.DineIn;
            _table = table;
            table.SetTableStatus(TableStatus.Occupied);
        }

        // constructor for deserialization
        public DineIn(string orderID, List<MealItem> mealItems, double totalAmount, OrderType orderType, OrderStatus orderStatus, DateTime orderPlacedTime, Table table, Kitchen kitchen)
            : base(orderID, mealItems, totalAmount, orderType, orderStatus, orderPlacedTime, kitchen)
        {
            _table = table;
        }

        // methods
        /// <summary>
        /// method to generate order id, dine in order id will start with DI
        /// </summary>
        /// <returns></returns>
        public override string GenerateOrderID()
        {
            string prefix = "DI";
            string placedTime = OrderPlacedTime.ToString("MMddyyyyHHmmssff");

            string orderID = prefix + placedTime;
            return orderID;
        }
        /// <summary>
        /// method to show order details, dine in order will show table number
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
            Console.WriteLine($"\u001b[33mTable: {_table.TableNum}\u001b[0m");
            Console.WriteLine($"\u001b[33mStatus: {OrderStatus}\u001b[0m");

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