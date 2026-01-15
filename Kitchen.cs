using System;
using System.Collections.Generic;
using ConsoleTables;

namespace RIS
{
    public class Kitchen : IObserver
    {
        // attributes
        private List<Order> _orders = new List<Order>();
        public List<Order> Orders
        {
            get
            {
                return _orders;
            }
        }

        // observer pattern
        public void LoadOrders(List<Order> orders)
        {
            _orders = orders;
        }
        public void Update(ISubject order)
        {
            // determine which order type
            // dine in order
            if (order is DineIn)
            {
                // convert Order to concrete DineIn class
                DineIn? dineInOrder = order as DineIn;

                if (dineInOrder != null)
                {
                    if (dineInOrder.OrderStatus == OrderStatus.Unconfirmed)
                    {
                        dineInOrder.UpdateOrderStatus(OrderStatus.Preparing);

                        // add dine in order to orders
                        _orders.Add(dineInOrder);
                    }
                    else if (dineInOrder.OrderStatus == OrderStatus.Preparing)
                    {
                        dineInOrder.UpdateOrderStatus(OrderStatus.Ready);
                    }
                    else if (dineInOrder.OrderStatus == OrderStatus.Ready)
                    {
                        dineInOrder.UpdateOrderStatus(OrderStatus.Served);
                    }
                    else if (dineInOrder.OrderStatus == OrderStatus.Ready)
                    {
                        dineInOrder.UpdateOrderStatus(OrderStatus.Served);
                    }
                    else if (dineInOrder.OrderStatus == OrderStatus.Served)
                    {
                        dineInOrder.UpdateOrderStatus(OrderStatus.Completed);

                        dineInOrder.Table.SetTableStatus(TableStatus.Free);
                    }
                    else
                    {
                        dineInOrder.UpdateOrderStatus(OrderStatus.Cancelled);
                        _orders.Remove(dineInOrder);
                    }
                }
            }
            // take away order
            else if (order is TakeAway)
            {
                // convert Order to concrete TakeAway class
                TakeAway? takeAwayOrder = order as TakeAway;

                if (takeAwayOrder != null)
                {
                    if (takeAwayOrder.OrderStatus == OrderStatus.Unconfirmed)
                    {
                        takeAwayOrder.UpdateOrderStatus(OrderStatus.Preparing);

                        // add take away order to orders
                        _orders.Add(takeAwayOrder);
                    }
                    else if (takeAwayOrder.OrderStatus == OrderStatus.Preparing)
                    {
                        takeAwayOrder.UpdateOrderStatus(OrderStatus.Ready);
                    }
                    else if (takeAwayOrder.OrderStatus == OrderStatus.Ready)
                    {
                        takeAwayOrder.UpdateOrderStatus(OrderStatus.Completed);
                    }
                    else
                    {
                        takeAwayOrder.UpdateOrderStatus(OrderStatus.Cancelled);
                        _orders.Remove(takeAwayOrder);
                    }
                }
            }
            // delivery order
            else if (order is Delivery)
            {
                // convert Order to concrete Delivery class
                Delivery? deliveryOrder = order as Delivery;

                if (deliveryOrder != null)
                {
                    if (deliveryOrder.OrderStatus == OrderStatus.Unconfirmed)
                    {
                        deliveryOrder.UpdateOrderStatus(OrderStatus.Preparing);

                        // add delivery order to orders
                        _orders.Add(deliveryOrder);
                    }
                    else if (deliveryOrder.OrderStatus == OrderStatus.Preparing)
                    {
                        deliveryOrder.UpdateOrderStatus(OrderStatus.Ready);
                    }
                    else if (deliveryOrder.OrderStatus == OrderStatus.Ready)
                    {
                        deliveryOrder.UpdateOrderStatus(OrderStatus.OnTheWay);
                    }
                    else if (deliveryOrder.OrderStatus == OrderStatus.OnTheWay)
                    {
                        deliveryOrder.UpdateOrderStatus(OrderStatus.Delivered);
                    }
                    else
                    {
                        deliveryOrder.UpdateOrderStatus(OrderStatus.Cancelled);
                        _orders.Remove(deliveryOrder);
                    }
                }
            }

            // write to json file
            DataHelper.WriteOrdersToJson(_orders);
        }

        // constructor
        public Kitchen()
        {
            // read existing active orders from json and load to kitchen
            _orders = DataHelper.ReadOrdersFromJson(this);
        }

        // methods
        /// <summary>
        /// return all orders information as a table
        /// </summary>
        public ConsoleTable GetOrdersTableView()
        {
            // index of order
            int idx = 0;

            ConsoleTable ordersTableView = new ConsoleTable("Index", "Order ID", "Type", "Status", "Total Amount");

            foreach (Order order in Orders)
            {
                order.ShowOrder(ordersTableView, idx);

                idx++;
            }

            return ordersTableView;
        }

        /// <summary>
        /// view order details
        /// </summary>
        public void ViewOrderDetails()
        {
            // initialize variables
            int selectedIdx;
            Order selectedOrder;

            // input order index to view corresponding order details
            selectedIdx = UI.TakeInt("order index", 0, _orders.Count() - 1);
            selectedOrder = _orders[selectedIdx];

            selectedOrder.ShowOrderDetails();
        }
        /// <summary>
        /// Update order status, handled by observer pattern
        /// </summary>
        public void UpdateOrderStatus()
        {
            // initialize variables
            int selectedIdx;
            Order selectedOrder;
            GetOrdersTableView();

            // input order index to view corresponding order details
            selectedIdx = UI.TakeInt("order index", 0, _orders.Count() - 1);
            selectedOrder = _orders[selectedIdx];

            selectedOrder.Notify();
        }
        /// <summary>
        /// Cancel order
        /// </summary>
        public void CancelOrder()
        {
            // initialize variables
            int selectedIdx;
            Order selectedOrder;
            GetOrdersTableView();

            // input order index to view corresponding order details
            selectedIdx = UI.TakeInt("order index", 0, _orders.Count() - 1);
            selectedOrder = _orders[selectedIdx];

            selectedOrder.UpdateOrderStatus(OrderStatus.Cancelled);
            selectedOrder.Notify();
        }
        public Order getOrder()
        {
            // input order index to view corresponding order details
            int selectedIdx = UI.TakeInt("order index", 0, _orders.Count() - 1);
            return _orders[selectedIdx];

        }
    }
}