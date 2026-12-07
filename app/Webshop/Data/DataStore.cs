using Webshop.Models;

namespace Webshop.Data
{
    internal class DataStore
    {
        public List<Product> Products { get; } = new();
        public List<Customer> Customers { get; } = new();
        public List<Order> Orders { get; } = new();

    }
}
