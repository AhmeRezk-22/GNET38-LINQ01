using System;
using System.Collections.Generic;
using System.Linq;

// ======== Data Setup ========
var products = Product.GetProductList();
var customers = Customer.GetCustomerList();

// ==============================
// Q1: Top 3 most expensive products
// ==============================
var top3 = products.OrderByDescending(p => p.UnitPrice).Take(3);
Console.WriteLine("=== Q1: Top 3 Most Expensive ===");
foreach (var p in top3)
    Console.WriteLine($"{p.ProductName} - ${p.UnitPrice}");

// ==============================
// Q2: Page 2, page size = 5
// ==============================
int pageSize = 5, pageNumber = 2;
var page2 = products.Skip((pageNumber - 1) * pageSize).Take(pageSize);
Console.WriteLine("\n=== Q2: Page 2 (size=5) ===");
foreach (var p in page2)
    Console.WriteLine(p.ProductName);

// ==============================
// Q3: TakeWhile UnitPrice < 25
// ==============================
var cheap = products.OrderBy(p => p.UnitPrice)
                    .TakeWhile(p => p.UnitPrice < 25);
Console.WriteLine("\n=== Q3: TakeWhile Price < $25 ===");
foreach (var p in cheap)
    Console.WriteLine($"{p.ProductName} - ${p.UnitPrice}");

// ==============================
// Q4: ALL Seafood in stock?
// ==============================
bool allSeafoodInStock = products
    .Where(p => p.Category == "Seafood")
    .All(p => p.UnitsInStock > 0);
Console.WriteLine($"\n=== Q4: All Seafood in stock? {allSeafoodInStock} ===");

// ==============================
// Q5: IDs list contains 9?
// ==============================
int[] ids = { 3, 9, 13, 18 };
bool contains9 = ids.Contains(9);
Console.WriteLine($"\n=== Q5: Contains 9? {contains9} ===");

// ==============================
// Q6: Group by Category + count
// ==============================
var grouped = products.GroupBy(p => p.Category);
Console.WriteLine("\n=== Q6: Group by Category ===");
foreach (var g in grouped)
    Console.WriteLine($"{g.Key}: {g.Count()} products");

// ==============================
// Q7: Group by Category → product names only
// ==============================
Console.WriteLine("\n=== Q7: Category → Names ===");
foreach (var g in grouped)
{
    Console.WriteLine($"[{g.Key}]");
    foreach (var name in g.Select(p => p.ProductName))
        Console.WriteLine($"  - {name}");
}

// ==============================
// Q8: Categories with MORE THAN 3 products
// ==============================
var bigCategories = products.GroupBy(p => p.Category)
                            .Where(g => g.Count() > 3)
                            .Select(g => g.Key);
Console.WriteLine("\n=== Q8: Categories > 3 products ===");
foreach (var c in bigCategories)
    Console.WriteLine(c);

// ==============================
// Q9: QUERY SYNTAX - Group customers by Country
// ==============================
Console.WriteLine("\n=== Q9: Customers grouped by Country ===");
var customerGroups =
    from c in customers
    group c by c.Country into g
    select new
    {
        Country = g.Key,
        Count = g.Count(),
        TotalOrderValue = g.Sum(c => c.Orders?.Sum(o => o.Total) ?? 0)
    };
foreach (var cg in customerGroups)
    Console.WriteLine($"{cg.Country} | Count: {cg.Count} | Total: {cg.TotalOrderValue:C}");

// ==============================
// Q10: Total UnitsInStock
// ==============================
int totalUnits = products.Sum(p => p.UnitsInStock);
Console.WriteLine($"\n=== Q10: Total Units In Stock: {totalUnits} ===");

// ==============================
// Q11: Cheapest & Most Expensive
// ==============================
decimal minPrice = products.Min(p => p.UnitPrice);
decimal maxPrice = products.Max(p => p.UnitPrice);
Console.WriteLine($"\n=== Q11: Cheapest: ${minPrice} | Most Expensive: ${maxPrice} ===");

// ==============================
// Q12: Distinct Categories
// ==============================
var categories = products.Select(p => p.Category).Distinct();
Console.WriteLine("\n=== Q12: Distinct Categories ===");
foreach (var c in categories)
    Console.WriteLine(c);

// ==============================
// Q13: setA EXCEPT setB
// ==============================
int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
int[] setB = { 3, 6, 9, 12, 15, 13 };
var onlyInA = setA.Except(setB);
Console.WriteLine("\n=== Q13: In A but NOT in B ===");
foreach (var id in onlyInA)
    Console.WriteLine(id);

// ==============================
// Q14: list1 EXCEPT list2 (case-insensitive)
// ==============================
string[] list1 = { "Germany", "France", "UK", "Spain" };
string[] list2 = { "france", "SPAIN", "Italy" };
var onlyInList1 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
Console.WriteLine("\n=== Q14: In list1 NOT in list2 ===");
foreach (var country in onlyInList1)
    Console.WriteLine(country);

// ==============================
// Q15: Dictionary<int, Product> keyed by ProductID
// ==============================
var productDict = products.ToDictionary(p => p.ProductID);
var product18 = productDict[18];
Console.WriteLine($"\n=== Q15: Product ID=18 → {product18.ProductName} ===");

// ==============================
// Q16: First product price > $50
// ==============================
var firstOver50 = products.First(p => p.UnitPrice > 50);
Console.WriteLine($"\n=== Q16: First > $50 → {firstOver50.ProductName} ===");

// ==============================
// Q17: FirstOrDefault price > $500 (returns null)
// ==============================
var over500 = products.FirstOrDefault(p => p.UnitPrice > 500);
Console.WriteLine($"\n=== Q17: First > $500 → {over500?.ProductName ?? "null"} ===");

// ==============================
// Q18: Multiplication table for 7
// ==============================
Console.WriteLine("\n=== Q18: Multiplication Table x7 ===");
var multTable = Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}");
foreach (var line in multTable)
    Console.WriteLine(line);

// ==============================
// Q19: Even numbers between 1 and 30
// ==============================
var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
Console.WriteLine("\n=== Q19: Even numbers 1-30 ===");
Console.WriteLine(string.Join(", ", evens));

// ==============================
// Q20: Concat first 3 product names + first 3 company names
// ==============================
var first3Products = products.Take(3).Select(p => p.ProductName);
var first3Companies = customers.Take(3).Select(c => c.CompanyName);
var combined = first3Products.Concat(first3Companies);
Console.WriteLine("\n=== Q20: Concat Products + Companies ===");
foreach (var item in combined)
    Console.WriteLine(item);

// ==============================
// Q21: Zip product + customer → "sold to"
// ==============================
var zipped = products.Zip(customers,
    (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
Console.WriteLine("\n=== Q21: Zip Products + Customers ===");
foreach (var line in zipped)
    Console.WriteLine(line);

// Add this using directive at the top of the file if Customer is in another namespace
// using <NamespaceWhereCustomerIsDefined>;

// Define a minimal Customer class if it does not exist
public class Customer
{
    public string CompanyName { get; set; }
    public string Country { get; set; }
    public List<Order> Orders { get; set; }

    public static List<Customer> GetCustomerList()
    {
        // Return mock data or implement as needed
        return new List<Customer>
        {
            new Customer
            {
                CompanyName = "Company A",
                Country = "USA",
                Orders = new List<Order>
                {
                    new Order { Total = 100 },
                    new Order { Total = 200 }
                }
            },
            new Customer
            {
                CompanyName = "Company B",
                Country = "Germany",
                Orders = new List<Order>
                {
                    new Order { Total = 150 }
                }
            },
            new Customer
            {
                CompanyName = "Company C",
                Country = "UK",
                Orders = new List<Order>()
            }
        };
    }
}

public class Order
{
    public decimal Total { get; set; }
}

public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string Category { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }

    public static List<Product> GetProductList()
    {
        // Return mock data or implement as needed
        return new List<Product>
        {
            new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 39 },
            new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
            new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00m, UnitsInStock = 53 },
            new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
            new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.00m, UnitsInStock = 120 },
            new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.00m, UnitsInStock = 15 },
            new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.00m, UnitsInStock = 6 },
            new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97.00m, UnitsInStock = 29 },
            new Product { ProductID = 10, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.00m, UnitsInStock = 31 },
            new Product { ProductID = 11, ProductName = "Queso Cabrales", Category = "Dairy Products", UnitPrice = 21.00m, UnitsInStock = 22 },
            new Product { ProductID = 12, ProductName = "Queso Manchego La Pastora", Category = "Dairy Products", UnitPrice = 38.00m, UnitsInStock = 86 },
            new Product { ProductID = 13, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6.00m, UnitsInStock = 24 },
            new Product { ProductID = 14, ProductName = "Tofu", Category = "Produce", UnitPrice = 23.25m, UnitsInStock = 35 },
            new Product { ProductID = 15, ProductName = "Genen Shouyu", Category = "Condiments", UnitPrice = 15.50m, UnitsInStock = 39 },
            new Product { ProductID = 16, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17.45m, UnitsInStock = 29 },
            new Product { ProductID = 17, ProductName = "Alice Mutton", Category = "Meat/Poultry", UnitPrice = 39.00m, UnitsInStock = 0 },
            new Product { ProductID = 18, ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62.50m, UnitsInStock = 42 },
            new Product { ProductID = 19, ProductName = "Teatime Chocolate Biscuits", Category = "Confections", UnitPrice = 9.20m, UnitsInStock = 25 },
            new Product { ProductID = 20, ProductName = "Sir Rodney's Marmalade", Category = "Confections", UnitPrice = 81.00m, UnitsInStock = 40 }
        };
    }
}