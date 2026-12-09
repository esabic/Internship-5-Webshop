using Webshop.Data;
using Webshop.Models;

namespace Webshop.Features
{
    internal class OrderManager(DataStore dataStore)
    {
        private List<Order> _orders = dataStore.Orders;
        public void PrintAllOrders()
        {
            Console.WriteLine();

            foreach (var order in _orders)
            {
                Console.WriteLine($"[{order.Id}] {order.Customer.FullName} | {order.Items.Count} items | {order.TotalPrice:F2} EUR | {order.DateOfOrder:yyyy-MM-dd} | {order.Status}");
            }
        }
    }
}
