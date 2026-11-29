using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Customer in USA ($5 shipping)
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("Daniel Carter", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Wireless Mechanical Keyboard", "KB-104", 79.99, 1));
        order1.AddProduct(new Product("USB-C Docking Station", "DC-208", 45.50, 2));
        order1.AddProduct(new Product("Ergonomic Mouse Pad", "MP-301", 12.00, 1));

        Console.WriteLine("========================================");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"\nTotal Price: ${order1.CalculateTotalCost():F2}");
        Console.WriteLine("========================================\n");

        // Order 2: International Customer ($35 shipping)
        Address address2 = new Address("Av. Elmer Faucett 2850", "Callao", "Lima", "Peru");
        Customer customer2 = new Customer("Brayan Sedano", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("27-Inch 4K Monitor", "MN-502", 320.00, 1));
        order2.AddProduct(new Product("HDMI 2.1 Braided Cable", "CB-119", 15.00, 2));

        Console.WriteLine("========================================");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"\nTotal Price: ${order2.CalculateTotalCost():F2}");
        Console.WriteLine("========================================");
    }
}