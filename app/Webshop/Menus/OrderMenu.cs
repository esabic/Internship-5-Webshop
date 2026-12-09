using Webshop.Data;
using Webshop.Features;

namespace Webshop.Menus
{
    internal class OrderMenu:BaseMenu
    {
        public OrderMenu(DataStore datastore)
        {
            var order = new OrderManager(datastore);

            AddOption("Show all orders", ()=> order.PrintAllOrders());
            AddOption("New order", () => { });
            AddOption("Change order status", () => { });
            AddOption("Return to previous menu", () => { });
        }

    }
}
