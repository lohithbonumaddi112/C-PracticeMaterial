using System;

namespace EventHandlerOrderManagement
{
    public class OrderEvent: EventArgs
    {
        public string? ProductName { get; set; }
        public int Quantity { get; set; }

    }
   public class OrderService
    {
        public event EventHandler<OrderEvent>? OrderPlaced;
        public int Id { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public void PlaceOrder()
        {
            Console.WriteLine($"Order placed: {ProductName} (Quantity: {Quantity})");
            OrderPlaced?.Invoke(this, new OrderEvent { ProductName = ProductName, Quantity = Quantity });
        }

    }
    class Program
    {
        static void SendConfirmationEmail(object? sender, OrderEvent e)
        {
            Console.WriteLine($"Confirmation email sent to customer for {e.ProductName} of Quantity {e.Quantity}");
        }
        static void UpdateInventory(object? sender, OrderEvent e)
        {
            Console.WriteLine($"Inventory updated for the {e.ProductName} of Quantity {e.Quantity}.");
        }
        static void NotifyWarehouse(object? sender, OrderEvent e)
        {
            Console.WriteLine($"Warehouse notified about the new order for {e.ProductName} of Quantity {e.Quantity}.");

        }
        static void Main(string[] args)
        {
            OrderService orderService = new OrderService { Id = 1, ProductName = "Laptop", Quantity = 2 };
            orderService.OrderPlaced += SendConfirmationEmail; 
            orderService.OrderPlaced += UpdateInventory;
            orderService.OrderPlaced += NotifyWarehouse;
            orderService.PlaceOrder();
            Console.WriteLine("Removing UpdateInventory handler...");
            orderService.OrderPlaced -= UpdateInventory;
            orderService.PlaceOrder();
        }
      
    }
}