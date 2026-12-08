using Webshop.Models;
using Webshop.Enums;

namespace Webshop.Data
{
    internal class SeedData(DataStore dataStore)
    {
        public void Fill()
        {
            AddSeedProducts();
            AddSeedCustomers();
            AddSeedOrders();
        }

        public void AddSeedProducts()
        {
            dataStore.Products.Add(new Product("Keyboard K1", ProductCategory.Peripherals, 49.99m, 12));
            dataStore.Products.Add(new Product("Mouse M2", ProductCategory.Peripherals, 24.50m, 20));
            dataStore.Products.Add(new Product("Monitor M24", ProductCategory.Electronics, 159.00m, 5));
            dataStore.Products.Add(new Product("Headphones H3", ProductCategory.Electronics, 79.90m, 8));
            dataStore.Products.Add(new Product("Webcam C1", ProductCategory.Electronics, 39.00m, 15));
            dataStore.Products.Add(new Product("Antivirus Pro", ProductCategory.Software, 29.90m, 2));
            dataStore.Products.Add(new Product("Office Suite", ProductCategory.Software, 99.00m, 50));
            dataStore.Products.Add(new Product("Mouse Pad", ProductCategory.Other, 9.99m, 30));
            dataStore.Products.Add(new Product("USB Stick 64GB", ProductCategory.Other, 12.49m, 40));
        }
        public void AddSeedCustomers()
        {
            dataStore.Customers.Add(new Customer("Ena", "Sabic"));
            dataStore.Customers.Add(new Customer("Lana", "Sabic"));
            dataStore.Customers.Add(new Customer("Filip", "Sabic"));
            dataStore.Customers.Add(new Customer("Josip", "Milic"));
            dataStore.Customers.Add(new Customer("Zrinka", "Vrgoc"));
            dataStore.Customers.Add(new Customer("Kresimir", "Vrgoc"));
            dataStore.Customers.Add(new Customer("Ela", "Vucic"));
            dataStore.Customers.Add(new Customer("Mihaela", "Saric"));
            dataStore.Customers.Add(new Customer("Petra", "Saric"));
            dataStore.Customers.Add(new Customer("Antonia", "Culjak"));

        }
        public void AddSeedOrders()
        {
            var products = dataStore.Products;
            var customers = dataStore.Customers;

            var order1 = new Order(customers[0], new DateOnly(2026, 12, 1));
            order1.AddItem(products[0], 2);
            order1.AddItem(products[7], 1);
            dataStore.Orders.Add(order1);

            var order2 = new Order(customers[1], new DateOnly(2026, 11, 20));
            order2.AddItem(products[2], 1);
            order2.AddItem(products[3], 1);
            order2.ChangeOrderStatus(OrderStatus.Shipped);
            dataStore.Orders.Add(order2);

            var order3 = new Order(customers[2], new DateOnly(2026, 11, 5));
            order3.AddItem(products[6], 2);
            order3.ChangeOrderStatus(OrderStatus.Delivered);
            dataStore.Orders.Add(order3);

            var order4 = new Order(customers[3], new DateOnly(2026, 10, 15));
            order4.AddItem(products[1], 3);
            order4.ChangeOrderStatus(OrderStatus.Cancelled);
            dataStore.Orders.Add(order4);
        }
    }
}
