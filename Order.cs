using System;
using System.Collections.Generic;
using ConsoleTables;
using Newtonsoft.Json;

namespace RIS
{
    public abstract class Order : ISubject
    {
        // attributes
        private readonly string _orderID;
        public string OrderID
        {
            get
            {
                return _orderID;
            }
        }
        private List<MealItem> _mealItems = new List<MealItem>();
        public List<MealItem> MealItems
        {
            get
            {
                return _mealItems;
            }
            set
            {
                _mealItems = value;
            }
        }
        private double _totalAmount;
        public double TotalAmount
        {
            get
            {
                return _totalAmount;
            }
        }
        private OrderType _orderType;
        public OrderType OrderType
        {
            get
            {
                return _orderType;
            }
            set
            {
                _orderType = value;
            }
        }
        private OrderStatus _orderStatus;
        public OrderStatus OrderStatus
        {
            get
            {
                return _orderStatus;
            }
        }
        private readonly DateTime _orderPlacedTime;
        public DateTime OrderPlacedTime
        {
            get
            {
                return _orderPlacedTime;
            }
        }

        // observer pattern
        [JsonIgnore]
        private List<IObserver> _observers = new List<IObserver>();
        [JsonIgnore]
        public List<IObserver> Observers
        {
            get
            {
                return _observers;
            }
        }
        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }
        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }
        public void Notify()
        {
            foreach (IObserver observer in _observers)
            {
                observer.Update(this);
            }
        }

        // constructor
        public Order(Kitchen kitchen)
        {
            _orderPlacedTime = DateTime.Now;
            _orderID = GenerateOrderID();
            _totalAmount = 0;
            _orderStatus = OrderStatus.Unconfirmed;

            // observer pattern
            Attach(kitchen);
        }

        /// <summary>
        /// Constructor for deserialization
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="mealItems"></param>
        /// <param name="totalAmount"></param>
        /// <param name="orderType"></param>
        /// <param name="orderStatus"></param>
        /// <param name="orderPlacedTime"></param>
        /// <param name="kitchen"></param>
        public Order(string orderID, List<MealItem> mealItems, double totalAmount, OrderType orderType, OrderStatus orderStatus, DateTime orderPlacedTime, Kitchen kitchen)
        {
            _orderID = orderID;
            _mealItems = mealItems;
            _totalAmount = totalAmount;
            _orderType = orderType;
            _orderStatus = orderStatus;
            _orderPlacedTime = orderPlacedTime;

            // observer pattern
            Attach(kitchen);
        }

        // methods
        /// <summary>
        /// abstract method for order id generation
        /// </summary>
        /// <returns></returns>
        public abstract string GenerateOrderID();
        /// <summary>
        /// display order id, status and total amount
        /// </summary>
        /// <param name="table">output formatter</param>
        /// <param name="idx">index of order</param>
        public void ShowOrder(ConsoleTable table, int idx)
        {
            table.AddRow(idx, OrderID, OrderType, OrderStatus, TotalAmount);
        }
        /// <summary>
        /// show order details
        /// </summary>
        public abstract void ShowOrderDetails();
        /// <summary>
        /// add new meal item to order
        /// </summary>
        /// <param name="newMealItem"></param>
        public void AddMealItem(MealItem newMealItem)
        {
            _mealItems.Add(newMealItem);

            CalculateTotal();
        }
        /// <summary>
        /// remove meal item from order
        /// </summary>
        /// <param name="mealItem"></param>
        public void RemoveMealItem(MealItem mealItem)
        {
            _mealItems.Remove(mealItem);

            CalculateTotal();
        }
        /// <summary>
        /// modify meal item quantity
        /// </summary>
        public void UpdateMealItemQuantity(MealItem selectedMealItem, int updatedQuantity)
        {
            foreach (MealItem mealItem in _mealItems)
            {
                if (mealItem == selectedMealItem)
                {
                    selectedMealItem.UpdateQuantity(updatedQuantity);

                    CalculateTotal();
                }
            }
        }
        /// <summary>
        /// get meal item by menu item
        /// </summary>
        public MealItem? GetMealItemByMenuItem(MenuItem menuItem)
        {
            foreach (MealItem mealItem in _mealItems)
            {
                if (mealItem.MenuItem == menuItem)
                {
                    return mealItem;
                }
            }
            return null;
        }
        /// <summary>
        /// update order status
        /// </summary>
        public void UpdateOrderStatus(OrderStatus orderStatus)
        {
            _orderStatus = orderStatus;
        }
        public void GenerateBill()
        {

        }
        public void RecordSales()
        {

        }
        /// <summary>
        /// calculate total amount of order
        /// </summary>
        public void CalculateTotal()
        {
            _totalAmount = 0;
            foreach (MealItem mealItem in _mealItems)
            {
                // summing up subtotal for each menu item
                _totalAmount += mealItem.MenuItem.Price * mealItem.Quantity;
            }
        }

        public void ProcessPayment(int method)
        {
            Payment payment;
            if (method == 0)
            {
                payment = new CardTransaction();
            }
            else if (method == 1)
            {
                payment = new CashTransaction();
            }
            else
            {
                payment = new CardTransaction();
            }

            if (payment.ProcessPayment(TotalAmount))
            {
                UpdateOrderStatus(OrderStatus.Completed);
                Notify();
            }
            else
            {
                return;
            }
        }
    }
}