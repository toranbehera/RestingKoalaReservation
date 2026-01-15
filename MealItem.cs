using System;
using System.Collections.Generic;

namespace RIS
{
    public class MealItem
    {
        // attributes
        private readonly int _mealItemID;
        public int MealItemID
        {
            get
            {
                return _mealItemID;
            }
        }
        private MenuItem _menuItem = null!;
        public MenuItem MenuItem
        {
            get
            {
                return _menuItem;
            }
        }
        private int _quantity;
        public int Quantity
        {
            get
            {
                return _quantity;
            }
        }

        // constructor
        public MealItem(MenuItem menuItem, int quantity)
        {
            _menuItem = menuItem;
            _quantity = quantity;
        }

        // methods
        /// <summary>
        /// modify quantity of menu item
        /// </summary>
        /// <param name="newQuantity"></param>
        public void UpdateQuantity(int newQuantity)
        {
            _quantity = newQuantity;
        }
    }
}