using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO;
using Newtonsoft.Json.Linq;


namespace RIS
{
    public static class DataHelper
    {
        // filepaths
        private static string _orderDBPath = "database/order.json";
        private static string _tableDBPath = "database/table.json";
        private static string _menuDBPath = "database/menu.json";
        private static string _employeeDBPath = "database/employee.json";

        // methods
        public static List<EmployeeAccount> ReadEmployeesFromJson()
        {
            List<EmployeeAccount> employees = new List<EmployeeAccount>();

            // Read JSON file
            string jsonText = File.ReadAllText(_employeeDBPath);

            // Deserialize JSON to list of dynamic objects
            dynamic[]? employeeDataList = JsonConvert.DeserializeObject<dynamic[]>(jsonText);

            if (employeeDataList != null)
            {
                // Create EmployeeAccount objects based on role
                foreach (var employeeData in employeeDataList)
                {
                    string role = employeeData["role"];
                    string employeeId = employeeData["employeeId"];
                    string name = employeeData["name"];
                    string password = employeeData["password"];

                    EmployeeAccount employee;

                    if (role == "Manager")
                    {
                        employee = new Manager(employeeId, name, password);
                    }
                    else if (role == "Waiter")
                    {
                        employee = new Waiter(employeeId, name, password);
                    }
                    else
                    {
                        // Handle other roles or errors
                        continue;
                    }

                    employees.Add(employee);
                }
            }

            return employees;
        }
        public static Menu ReadMenuFromJson()
        {
            Menu menu = new Menu();

            // Read JSON file
            string jsonText = File.ReadAllText(_menuDBPath);

            // Deserialize JSON to list of dynamic objects
            dynamic[]? menuItemDataList = JsonConvert.DeserializeObject<dynamic[]>(jsonText);

            if (menuItemDataList != null)
            {
                // Create EmployeeAccount objects based on role
                foreach (var menuItemData in menuItemDataList)
                {
                    int menuItemID = menuItemData["menuItemID"];
                    string title = menuItemData["title"];
                    double price = menuItemData["price"];

                    MenuItem menuItem = new MenuItem(menuItemID, title, price);

                    menu.AddMenuItem(menuItem);
                }
            }

            return menu;
        }
        public static List<Table> ReadTablesFromJson()
        {
            // Read JSON file
            string jsonText = File.ReadAllText(_tableDBPath);

            // Deserialize JSON to list of dynamic objects
            dynamic[]? tableDataList = JsonConvert.DeserializeObject<dynamic[]>(jsonText);

            List<Table> tables = new List<Table>();

            if (tableDataList != null)
            {
                // Create Table objects
                foreach (var tableData in tableDataList)
                {
                    int tableNum = tableData["tableNum"];
                    TableStatus tableStatus = Enum.Parse<TableStatus>((string)tableData["tableStatus"], true); // Parse enum value
                    int maxCapacity = tableData["maxCapacity"];

                    Table table = new Table(tableNum, tableStatus, maxCapacity);

                    tables.Add(table);
                }
            }

            return tables;
        }
        public static List<Order> ReadOrdersFromJson(Kitchen kitchen)
        {
            string jsonText = File.ReadAllText(_orderDBPath);
            var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto };

            List<dynamic>? readData = JsonConvert.DeserializeObject<List<dynamic>>(jsonText, settings);
            List<Order> orderData = new List<Order>();

            if (readData != null)
            {
                foreach (var order in readData)
                {
                    try
                    {
                        int orderTypeInt = order["OrderType"];
                        OrderType orderType = (OrderType)orderTypeInt;

                        string orderID = order["OrderID"];
                        List<MealItem> mealItems = JsonConvert.DeserializeObject<List<MealItem>>(order["MealItems"].ToString(), settings);
                        double totalAmount = order["TotalAmount"];
                        int orderStatusInt = order["OrderStatus"];
                        OrderStatus orderStatus = (OrderStatus)orderStatusInt;
                        DateTime orderPlacedTime = DateTime.Parse(order["OrderPlacedTime"].ToString());

                        switch (orderType)
                        {
                            case OrderType.DineIn:
                                Table table = JsonConvert.DeserializeObject<Table>(order["Table"].ToString(), settings);
                                DineIn dineIn = new DineIn(orderID, mealItems, totalAmount, orderType, orderStatus, orderPlacedTime, table, kitchen);
                                orderData.Add(dineIn);
                                break;
                            case OrderType.TakeAway:
                                Customer takeAwayCustomer = JsonConvert.DeserializeObject<Customer>(order["Customer"].ToString(), settings);
                                DateTime pickupTime = DateTime.Parse(order["PickupTime"].ToString());
                                TakeAway takeAway = new TakeAway(orderID, mealItems, totalAmount, orderType, orderStatus, orderPlacedTime, takeAwayCustomer, pickupTime, kitchen);
                                orderData.Add(takeAway);
                                break;
                            case OrderType.Delivery:
                                Customer deliveryCustomer = JsonConvert.DeserializeObject<Customer>(order["Customer"].ToString(), settings);
                                DateTime deliveryTime = DateTime.Parse(order["DeliveryTime"].ToString());
                                string address = order["Address"].ToString();
                                Delivery delivery = new Delivery(orderID, mealItems, totalAmount, orderType, orderStatus, orderPlacedTime, deliveryCustomer, deliveryTime, address, kitchen);
                                orderData.Add(delivery);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to deserialize order: {ex.Message}");
                    }
                }
            }

            return orderData;
        }
        public static void WriteOrdersToJson(List<Order> orders)
        {
            var settings = new JsonSerializerSettings { Formatting = Formatting.Indented };
            string json = JsonConvert.SerializeObject(orders, settings);

            try
            {
                // Write the JSON string to a file
                File.WriteAllText(_orderDBPath, json);

                Console.WriteLine("Order successfully appended to JSON file.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to append order to JSON: {ex.Message}");
            }
        }
    }
}