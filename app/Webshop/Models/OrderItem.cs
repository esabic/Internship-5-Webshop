namespace Webshop.Models
{
    internal class OrderItem
    {
       public Product Product { get; }
       
       public int Quantity { get; }

       public decimal UnitPrice { get; }
       public decimal TotalPrice => Quantity * UnitPrice;

       public OrderItem(Product product, int quantity)
       {
            Product = product;
            Quantity = quantity;
            UnitPrice = product.Price;
       }
     
    }
}
