using Webshop.Data;
using Webshop.Models;
using Webshop.Utils;
using Webshop.Enums;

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

        public void ChangeStatus()
        {
            if (_orders.Count == 0)
            {
                Console.WriteLine("There are no orders!");
                return;
            }

            PrintAllOrders();

            Guid? id = InputReader.ReadId("Write id of the order: ", "Do you want to cancel");

            if (id == null)
            {
                return;
            }

            var order = _orders.FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                Console.WriteLine($"There is no such order with id ({id})\n");
                return;
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                Console.WriteLine("Cancelled order cannot be changed.\n");
                return;
            }

            OrderStatus status = StatusMenu();

            if(status==order.Status)
            {
                Console.WriteLine("Order already has that status.\n");
                return;
            }

            if (!InputReader.QuestionYesNo($"Do you want to change order status to {status}"))
            {
                return;
            }

            order.ChangeOrderStatus(status);
            Console.WriteLine("Status changed!\n");

        }

        private OrderStatus StatusMenu()
        {
            var statuses = Enum.GetValues<OrderStatus>();
            for (int i = 0; i < statuses.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {statuses[i]}");
            }

            var option = InputReader.ReadInt($"Choose between (1-{statuses.Length}): ", 1, statuses.Length);

            return statuses[option - 1];
        }

    }
}
