using ConsoleTables;

namespace RIS
{
    public class Menu
    {
        // attributes
        private List<MenuItem> _menuItems = new List<MenuItem>();
        public List<MenuItem> MenuItems
        {
            get
            {
                return _menuItems;
            }
        }

        // constructor
        public Menu()
        {

        }

        /// <summary>
        /// get menu item by menu item id
        /// </summary>
        /// <param name="menuItemID">menu item id</param>
        /// <returns>Menu Item which matches the id</returns>
        public MenuItem? GetMenuItemByID(int menuItemID)
        {
            foreach (MenuItem menuItem in _menuItems)
            {
                if (menuItem.MenuItemID == menuItemID)
                {
                    return menuItem;
                }
            }

            return null;
        }

        // methods
        /// <summary>
        /// add new menu item to menu (manager only)
        /// </summary>
        /// <param name="menuItem"></param>
        public void AddMenuItem(MenuItem newMenuItem)
        {
            _menuItems.Add(newMenuItem);
        }
        /// <summary>
        /// remove menu item from menu (manager only)
        /// </summary>
        /// <param name="menuItem"></param>
        public void RemoveMenuItem(MenuItem menuItem)
        {
            _menuItems.Remove(menuItem);
        }
        /// <summary>
        /// Method to show menu
        /// </summary>
        public void ShowMenu()
        {
            UI.PrintTitle("Relaxing Koala Hawthorn Menu");
            Console.WriteLine();

            ConsoleTable menuTable = new ConsoleTable("Menu Item ID", "Menu Item Title", "Price");

            foreach (MenuItem menuItem in _menuItems)
            {
                menuTable.AddRow(menuItem.MenuItemID, menuItem.Title, menuItem.Price);
            }
            menuTable.Write(Format.MarkDown);
        }
    }
}