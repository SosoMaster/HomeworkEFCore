using Microsoft.EntityFrameworkCore;
using NorthWindDb;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var db = new NorthwindContext();

        Console.WriteLine("=== Customers from Germany ===");

        var customers = db.Customers
            .Where(c => c.Country == "Germany")
            .ToList();

        foreach (var c in customers)
            Console.WriteLine($"{c.CustomerID} - {c.CompanyName}");

        Console.WriteLine("\n=== Orders with employees ===");

        var orders = db.Orders
            .Include(o => o.Employee)
            .Include(o => o.Customer)
            .Take(5)
            .ToList();

        foreach (var o in orders)
            Console.WriteLine($"{o.OrderID} | {o.Customer.CompanyName} | {o.Employee.LastName}");

        Console.WriteLine("\n=== Products in orders ===");

        var products = db.OrderDetails
            .Include(od => od.Product)
            .Take(10)
            .ToList();

        foreach (var p in products)
            Console.WriteLine($"{p.Product.ProductName} | Qty: {p.Quantity}");

        AddCustomer(db);
    }

    static void AddCustomer(NorthwindContext db)
    {
        var customer = new Customer
        {
            CustomerID = "NEW01",
            CompanyName = "New Company",
            ContactName = "Ivan Ivanov",
            City = "Sofia",
            Country = "Bulgaria"
        };

        db.Customers.Add(customer);
        db.SaveChanges();

        Console.WriteLine("\nCustomer added.");
    }
}
