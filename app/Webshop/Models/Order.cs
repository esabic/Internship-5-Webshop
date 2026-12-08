using Webshop.Enums;

namespace Webshop.Models
{
    internal class Order
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Customer Customer { get; }
        public DateOnly DateOfOrder { get; }
        public OrderStatus Status { get; private set; }

        public List<OrderItem> Items { get; } = new();
        public decimal TotalPrice => Items.Sum(x => x.TotalPrice);
        public Order(Customer customer, DateOnly dateOfOrder, OrderStatus status = OrderStatus.InProgress)
        {
            Customer = customer;
            DateOfOrder = dateOfOrder;
            Status = status;
        }

        public bool AddItem(Product product, int quantity)
        {
            if (!product.DecrementStockQuantity(quantity))
            {
                return false;
            }

            Items.Add(new OrderItem(product, quantity));
            return true;

        }

        public bool ChangeOrderStatus(OrderStatus status)
        {
            if (Status == OrderStatus.Cancelled)
            {
                return false;
            }

            if (status == OrderStatus.Cancelled)
            {
                foreach (var item in Items)
                {
                    item.Product.IncrementStockQuantity(item.Quantity);
                }
            }

            Status = status;
            return true;
        }

    }
}
