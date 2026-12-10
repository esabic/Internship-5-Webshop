using Webshop.Data;
using Webshop.Models;
using Webshop.Utils;
using Webshop.Enums;
using System.Runtime.InteropServices;

namespace Webshop.Features
{
    internal class OrderManager(DataStore dataStore)
    {
        private List<Order> _orders = dataStore.Orders;

        private const int MAX_PRODUCTS_PER_ORDER = 500;
        public void PrintAllOrders()
        {
            Console.WriteLine();

            foreach (var order in _orders)
            {
                Console.WriteLine($"[{order.Id}] {order.Customer.FullName} | {order.Items.Count} items | {order.TotalPrice:F2} EUR | {order.DateOfOrder:yyyy-MM-dd} | {order.Status}");
            }
        }

        public void AddNewOrder()
        {
            Customer customer = ChooseCustomer();

            var order = new Order(customer, DateOnly.FromDateTime(DateTime.Now));

            while (true)
            {
                var product = ChooseProduct();

                if (product != null)
                {

                    var quantity = InputReader.ReadInt($"Write quantity: ", 1, MAX_PRODUCTS_PER_ORDER);

                    if (order.AddItem(product, quantity))
                    {
                        Console.WriteLine("Item added.");
                    }
                    else
                    {
                        Console.WriteLine("Requested quantity exceeds available stock.");
                    }
                }
                if (!InputReader.QuestionYesNo("Add another item"))
                {
                    break;
                }
            }

                if (order.Items.Count == 0)
                {
                    Console.WriteLine("Order has no items and was not saved.");

                    return;
                }

                if(InputReader.QuestionYesNo("Confirm order"))
                {
                    _orders.Add(order);
                    Console.WriteLine("Order saved.");
                }
                else
                {
                    order.ChangeOrderStatus(OrderStatus.Cancelled);
                    Console.WriteLine("Order discarded.");
                }
                
        }

        

        private Customer ChooseCustomer()
        {
            List<Customer> customers = dataStore.Customers;

            for(int i =0; i<customers.Count; i++)
            {
                Console.WriteLine($"{i+1} - {customers[i].FullName}");
            }

            var option = InputReader.ReadInt("Choose customer: ", 1, customers.Count);

            return customers[option-1];

        }

        private Product? ChooseProduct()
        {
            
            new ProductManager(dataStore).PrintAllProducts();

            Guid? id = InputReader.ReadId("Write id of the product: ", "Do you want to cancel");

            if (id == null)
            {
                return null;
            }
            var product = dataStore.Products.FirstOrDefault(p => p.Id==id);
            if(product==null)
            {
                Console.WriteLine("There is no product with that id!");
            }

            return product;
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
                Console.WriteLine("Order status change cancelled!");
                return;
            }

            order.ChangeOrderStatus(status);
            Console.WriteLine("Status changed successfully!\n");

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
