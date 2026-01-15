using System;
using System.Collections.Generic;

namespace RIS
{
    public class MenuItem
    {
        // attributes
        private readonly int _menuItemID;
        public int MenuItemID
        {
            get
            {
                return _menuItemID;
            }
        }
        private readonly string _title = "";
        public string Title
        {
            get
            {
                return _title;
            }
        }
        private double _price;
        public double Price
        {
            get
            {
                return _price;
            }
        }

        // constructor
        public MenuItem(int menuItemID, string title, double price)
        {
            _menuItemID = menuItemID;
            _title = title;
            _price = price;
        }

        // methods
        /// <summary>
        /// modify price of menu item
        /// </summary>
        /// <param name="newPrice"></param>
        public void UpdatePrice(double newPrice)
        {
            _price = newPrice;
        }
    }
}