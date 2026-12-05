using System;

class Program
{
    static void Main(string[] args)
    {
        Address customer1Address = new Address("123 st", "Rexburg", "Idaho", "USA");
        Customer customer1 = new Customer("John", customer1Address);
        Product cust1Product1 = new Product("120hr deodorant", 1, 1, 9.75);
        Product cust1Product2 = new Product("Nose plugs", 2, 10, 1.99);
        List<Product> order1Products = [cust1Product1, cust1Product2];
        Order order1 = new Order(order1Products, customer1);

        Address customer2Address = new Address("321 st", "Grubxer", "Kalalla", "Africa");
        Customer customer2 = new Customer("Kameal", customer2Address);
        Product cust2Product1 = new Product("Kid's Trampoline", 3, 1, 157.99);
        Product cust2Product2 = new Product("120hr deodorant", 1, 1, 1.99);
        List<Product> order2Products = [cust2Product1, cust2Product2];
        Order order2 = new Order(order2Products, customer2);

        List<Order> orders = [order1, order2];

        foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.GetTotalCost():0.00}");
            Console.WriteLine();
        }
    }
}