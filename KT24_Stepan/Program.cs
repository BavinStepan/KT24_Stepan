using System;

class Program
{
    static void Main()
    {
        var products = new Repository<Product>();
        products.Add(new Product { Id = 1, Name = "Клавиатура" });
        products.Add(new Product { Id = 2, Name = "Мышь" });

        var customers = new Repository<Customer>();
        customers.Add(new Customer { Id = 1, Email = "stepan@example.com" });
        customers.Add(new Customer { Id = 2, Email = "ivan@example.com" });

        Console.WriteLine($"Product с Id=2: {products.GetById(2)}");
        Console.WriteLine($"Product с Id=99: {products.GetById(99)?.ToString() ?? "<null>"}");
        Console.WriteLine();
        Console.WriteLine($"Customer с Id=1: {customers.GetById(1)}");
        Console.WriteLine($"Customer с Id=99: {customers.GetById(99)?.ToString() ?? "<null>"}");
    }
}
