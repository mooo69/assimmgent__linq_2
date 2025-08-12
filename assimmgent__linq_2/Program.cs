using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public static class ListGenerators
{
    public static List<Product> Products { get; } = new List<Product>
    {
        new Product { ProductID = 1, ProductName = "Apple", UnitPrice = 500, UnitsInStock = 10, Category = "Fruit" },
        new Product { ProductID = 2, ProductName = "Laptop", UnitPrice = 1500, UnitsInStock = 0, Category = "Electronics" }
    };

    public static List<Customer> Customers { get; } = new List<Customer>
    {
        new Customer { CustomerID = "C001", CompanyName = "Acme Corp", City = "Washington", Orders = new List<Order> { new Order { OrderID = 1 } } },
        new Customer { CustomerID = "C002", CompanyName = "Beta LLC", City = "Seattle", Orders = new List<Order> { new Order { OrderID = 2 } } }
    };
}

public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
    public string Category { get; set; }
}

public class Customer
{
    public string CustomerID { get; set; }
    public string CompanyName { get; set; }
    public string City { get; set; }
    public List<Order> Orders { get; set; }
}

public class Order
{
    public int OrderID { get; set; }
}

public class Program
{
    public static void Main()
    {
        var products = ListGenerators.Products;
        var customers = ListGenerators.Customers;

        #region LINQ - Element Operators

        var firstOutOfStock = products.First(p => p.UnitsInStock == 0);

        var expensiveProduct = products.FirstOrDefault(p => p.UnitPrice > 1000);

        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var secondNumberGreaterThanFive = Arr.Where(n => n > 5).Skip(1).First();

        #endregion

        #region LINQ - Aggregate Operators

        int[] arrAgg = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var oddNumbersCount = arrAgg.Count(n => n % 2 != 0);

        var customersAndOrderCounts = customers.Select(c => new
        {
            c.CustomerID,
            c.CompanyName,
            OrderCount = c.Orders.Count()
        });

        var categoriesAndProductCounts = products.GroupBy(p => p.Category)
                                                 .Select(g => new
                                                 {
                                                     Category = g.Key,
                                                     ProductCount = g.Count()
                                                 });

        int[] arrSum = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var totalSum = arrSum.Sum();

        string[] words = File.ReadAllLines("dictionary_english.txt");

        var totalCharacters = words.Sum(w => w.Length);

        var minLength = words.Min(w => w.Length);

        var maxLength = words.Max(w => w.Length);

        var averageLength = words.Average(w => w.Length);

        var totalUnitsByCategory = products.GroupBy(p => p.Category)
                                           .Select(g => new
                                           {
                                               Category = g.Key,
                                               TotalUnits = g.Sum(p => p.UnitsInStock)
                                           });

        var cheapestPriceByCategory = products.GroupBy(p => p.Category)
                                               .Select(g => new
                                               {
                                                   Category = g.Key,
                                                   CheapestPrice = g.Min(p => p.UnitPrice)
                                               });

        var productsWithCheapestPrice =
            from p in products
            group p by p.Category into g
            let minPrice = g.Min(p => p.UnitPrice)
            select new
            {
                Category = g.Key,
                Products = g.Where(p => p.UnitPrice == minPrice)
            };

        var mostExpensivePriceByCategory = products.GroupBy(p => p.Category)
                                                  .Select(g => new
                                                  {
                                                      Category = g.Key,
                                                      MostExpensivePrice = g.Max(p => p.UnitPrice)
                                                  });

        var productsWithMostExpensivePrice = products.GroupBy(p => p.Category)
                                                    .Select(g => new
                                                    {
                                                        Category = g.Key,
                                                        Products = g.Where(p => p.UnitPrice == g.Max(prod => prod.UnitPrice))
                                                    });

        var averagePriceByCategory = products.GroupBy(p => p.Category)
                                             .Select(g => new
                                             {
                                                 Category = g.Key,
                                                 AveragePrice = g.Average(p => p.UnitPrice)
                                             });

        #endregion

        #region LINQ - Set Operators

        var uniqueCategories = products.Select(p => p.Category).Distinct();

        var firstLettersFromProducts = products.Select(p => p.ProductName.FirstOrDefault());
        var firstLettersFromCustomers = customers.Select(c => c.CompanyName.FirstOrDefault());
        var uniqueFirstLetters = firstLettersFromProducts.Union(firstLettersFromCustomers);

        var commonFirstLetters = firstLettersFromProducts.Intersect(firstLettersFromCustomers);

        var productFirstLettersOnly = firstLettersFromProducts.Except(firstLettersFromCustomers);

        var productLastThree = products.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : null);
        var customerLastThree = customers.Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : null);
        var combinedLastThree = productLastThree.Concat(customerLastThree);

        #endregion

        #region LINQ - Partitioning Operators

        var waCustomers = customers.Where(c => c.City == "Washington");
        var firstThreeWaOrders = waCustomers.SelectMany(c => c.Orders).Take(3);

        var ordersExcludingFirstTwo = waCustomers.SelectMany(c => c.Orders).Skip(2);

        int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var result = numbers.TakeWhile((n, index) => n >= index);

        var elementsFromFirstDivisibleByThree = numbers.SkipWhile(n => n % 3 != 0);

        var elementsFromFirstLessThanPosition = numbers.SkipWhile((n, index) => n >= index);

        #endregion

        #region LINQ - Quantifiers

        string[] wordsQuantifier = File.ReadAllLines("dictionary_english.txt");
        var hasEi = wordsQuantifier.Any(w => w.Contains("ei"));

        var categoriesWithOutOfStock = products.GroupBy(p => p.Category)
                                               .Where(g => g.Any(p => p.UnitsInStock == 0));

        var categoriesWithAllInStock = products.GroupBy(p => p.Category)
                                               .Where(g => g.All(p => p.UnitsInStock > 0));

        #endregion

        #region LINQ - Grouping Operators

        List<int> numbersList = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
        var groupedByRemainder = numbersList.GroupBy(n => n % 5);

        string[] dictionaryWords = File.ReadAllLines("dictionary_english.txt");
        var groupedByFirstLetter = dictionaryWords.GroupBy(w => w.FirstOrDefault());

        string[] wordsToGroup = { "from", "salt", "earn", " last", "near", "form" };
        var groupedByAnagram = wordsToGroup.GroupBy(w => string.Concat(w.Trim().OrderBy(c => c)));

        #endregion

        #region LINQ - Transformation Operators

        var productNames = products.Select(p => p.ProductName);

        string[] wordsToTransform = { "aPPLE", "BlUeBeRrY", "cHeRry" };
        var transformedWords = wordsToTransform.Select(w => new
        {
            Original = w,
            Uppercase = w.ToUpper(),
            Lowercase = w.ToLower()
        });

        var productProperties = products.Select(p => new
        {
            p.ProductID,
            p.ProductName,
            Price = p.UnitPrice,
            p.Category
        });

        int[] arrMatch = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var positionMatches = arrMatch.Select((number, index) => new
        {
            Number = number,
            InPlace = (number == index)
        });

        #endregion
    }
}