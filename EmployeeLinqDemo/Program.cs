using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqAggregationDemo
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int PersonId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Sample Data
            List<Person> people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 1, 15) },
                new Order { OrderId = 2, PersonId = 2, Amount = 50,  OrderDate = new DateTime(2025, 2, 20) },
                new Order { OrderId = 3, PersonId = 1, Amount = 75,  OrderDate = new DateTime(2025, 3, 5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 3, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 4, 10) }
            };

            // ------------------- 1. Aggregation Operations -------------------
            Console.WriteLine("=== Aggregation Operations ===");

            var personOrders = people.GroupJoin(
                orders,
                p => p.Id,
                o => o.PersonId,
                (person, personOrders) => new
                {
                    person.Name,
                    TotalOrders = personOrders.Count(),
                    TotalAmount = personOrders.Sum(o => o.Amount),
                    MinAmount = personOrders.Any() ? personOrders.Min(o => o.Amount) : 0,
                    MaxAmount = personOrders.Any() ? personOrders.Max(o => o.Amount) : 0,
                    AvgAmount = personOrders.Any() ? personOrders.Average(o => o.Amount) : 0
                });

            foreach (var p in personOrders)
            {
                Console.WriteLine($"{p.Name} → Orders: {p.TotalOrders}, Total: {p.TotalAmount}, " +
                                  $"Min: {p.MinAmount}, Max: {p.MaxAmount}, Avg: {p.AvgAmount:F2}");
            }

            // Average order amount for people older than 30
            var avgOlderThan30 = (from o in orders
                                  join p in people on o.PersonId equals p.Id
                                  where p.Age > 30
                                  select o.Amount).Average();

            Console.WriteLine($"\nAverage order amount for people older than 30: {avgOlderThan30:F2}");

            // ------------------- 2. Element Operators -------------------
            Console.WriteLine("\n=== Element Operators ===");

            var specificDate = new DateTime(2025, 3, 5);
            var singleOrder = orders.SingleOrDefault(o => o.OrderDate == specificDate);
            if (singleOrder != null)
                Console.WriteLine($"Order on {specificDate:yyyy-MM-dd}: Id={singleOrder.OrderId}, Amount={singleOrder.Amount}");
            else
                Console.WriteLine($"No order found on {specificDate:yyyy-MM-dd}");

            var firstHighOrder = orders.FirstOrDefault(o => o.Amount > 150);
            if (firstHighOrder != null)
                Console.WriteLine($"First order >150: Id={firstHighOrder.OrderId}, Amount={firstHighOrder.Amount}");
            else
                Console.WriteLine("No order found with amount > 150");

            // ------------------- 3. Quantifier Operators -------------------
            Console.WriteLine("\n=== Quantifier Operators ===");

            bool allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people placed at least one order? {allHaveOrders}");

            bool anyHighValue = orders.Any(o => o.Amount > 250);
            Console.WriteLine($"Any order >250? {anyHighValue}");

            // ------------------- 4. Collection Conversion -------------------
            Console.WriteLine("\n=== Collection Conversion ===");

            var orderDictionary = orders
                .GroupBy(o => people.First(p => p.Id == o.PersonId).Name)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var entry in orderDictionary)
            {
                Console.WriteLine($"{entry.Key} has {entry.Value.Count} order(s).");
            }

            Console.WriteLine("\n=== End of Report ===");
        }
    }
}
