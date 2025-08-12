using System;
using System.Linq;
using System.Collections.Generic;
namespace assimmgent__linq_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerators.ProductList;
            var customers = ListGenerators.CustomerList;

            #region Element Operators
            var q1 = products.First(p => p.UnitsInStock == 0);
            Console.WriteLine(q1);

            var q2 = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(q2);

            int[] arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var q3 = arr1.Where(n => n > 5).Skip(1).First();
            Console.WriteLine(q3);
            #endregion

            #region Aggregate Operators
            int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var a1 = arr2.Count(n => n % 2 == 1);
            Console.WriteLine(a1);

            var a2 = customers.Select(c => new { c.CustomerID, OrdersCount = c.Orders.Count() });
            foreach (var x in a2) Console.WriteLine($"{x.CustomerID}: {x.OrdersCount}");

            var a3 = products.GroupBy(p => p.Category)
                             .Select(g => new { Category = g.Key, Count = g.Count() });
            foreach (var x in a3) Console.WriteLine($"{x.Category}: {x.Count}");

            var a4 = arr2.Sum();
            Console.WriteLine(a4);

            var dict = System.IO.File.ReadAllLines("dictionary_english.txt");
            var a5 = dict.Sum(w => w.Length);
            Console.WriteLine(a5);

            var a6 = dict.Min(w => w.Length);
            Console.WriteLine(a6);

            var a7 = dict.Max(w => w.Length);
            Console.WriteLine(a7);

            var a8 = dict.Average(w => w.Length);
            Console.WriteLine(a8);

            var a9 = products.GroupBy(p => p.Category)
                             .Select(g => new { g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
            foreach (var x in a9) Console.WriteLine($"{x.Key}: {x.TotalUnits}");

            var a10 = products.GroupBy(p => p.Category)
                              .Select(g => new { g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            foreach (var x in a10) Console.WriteLine($"{x.Key}: {x.MinPrice}");

            var a11 = products.GroupBy(p => p.Category)
                              .Select(g => new { g.Key, Cheapest = g.Where(p => p.UnitPrice == g.Min(pp => pp.UnitPrice)) });
            foreach (var g in a11)
                foreach (var p in g.Cheapest) Console.WriteLine($"{g.Key}: {p.ProductName}");

            var a12 = products.GroupBy(p => p.Category)
                              .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            foreach (var x in a12) Console.WriteLine($"{x.Key}: {x.MaxPrice}");

            var a13 = products.GroupBy(p => p.Category)
                              .Select(g => new { g.Key, Expensive = g.Where(p => p.UnitPrice == g.Max(pp => pp.UnitPrice)) });
            foreach (var g in a13)
                foreach (var p in g.Expensive) Console.WriteLine($"{g.Key}: {p.ProductName}");

            var a14 = products.GroupBy(p => p.Category)
                              .Select(g => new { g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            foreach (var x in a14) Console.WriteLine($"{x.Key}: {x.AvgPrice:F2}");
            #endregion

            #region Set Operators
            var s1 = products.Select(p => p.Category).Distinct();
            foreach (var c in s1) Console.WriteLine(c);

            var s2 = products.Select(p => p.ProductName[0])
                             .Union(customers.Select(c => c.CompanyName[0]));
            foreach (var ch in s2) Console.WriteLine(ch);

            var s3 = products.Select(p => p.ProductName[0])
                             .Intersect(customers.Select(c => c.CompanyName[0]));
            foreach (var ch in s3) Console.WriteLine(ch);

            var s4 = products.Select(p => p.ProductName[0])
                             .Except(customers.Select(c => c.CompanyName[0]));
            foreach (var ch in s4) Console.WriteLine(ch);

            var s5 = products.Select(p => p.ProductName[^3..])
                             .Concat(customers.Select(c => c.CompanyName[^3..]));
            foreach (var str in s5) Console.WriteLine(str);
            #endregion

            #region Partitioning Operators
            var p1 = customers.Where(c => c.Region == "WA")
                              .SelectMany(c => c.Orders)
                              .Take(3);
            foreach (var o in p1) Console.WriteLine(o.OrderID);

            var p2 = customers.Where(c => c.Region == "WA")
                              .SelectMany(c => c.Orders)
                              .Skip(2);
            foreach (var o in p2) Console.WriteLine(o.OrderID);

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var p3 = numbers.TakeWhile((n, i) => n >= i);
            Console.WriteLine(string.Join(", ", p3));

            var p4 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine(string.Join(", ", p4));

            var p5 = numbers.SkipWhile((n, i) => n >= i);
            Console.WriteLine(string.Join(", ", p5));
            #endregion

            #region Quantifiers
            var qn1 = dict.Any(w => w.Contains("ei"));
            Console.WriteLine(qn1);

            var qn2 = products.GroupBy(p => p.Category)
                              .Where(g => g.Any(p => p.UnitsInStock == 0));
            foreach (var g in qn2) Console.WriteLine(g.Key);

            var qn3 = products.GroupBy(p => p.Category)
                              .Where(g => g.All(p => p.UnitsInStock > 0));
            foreach (var g in qn3) Console.WriteLine(g.Key);
            #endregion

            #region Grouping Operators
            List<int> numList = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var g1 = numList.GroupBy(n => n % 5);
            foreach (var g in g1)
            {
                Console.Write($"{g.Key}: ");
                Console.WriteLine(string.Join(", ", g));
            }

            var g2 = dict.GroupBy(w => w[0]);
            foreach (var g in g2)
            {
                Console.Write($"{g.Key}: ");
                Console.WriteLine(string.Join(", ", g));
            }

            string[] arrWords = { "from", "salt", "earn", "last", "near", "form" };
            var g3 = arrWords.GroupBy(w => String.Concat(w.OrderBy(c => c)));
            foreach (var g in g3)
            {
                Console.WriteLine($"{g.Key}: {string.Join(", ", g)}");
            }
            #endregion

            #region Transformation Operators
            var t1 = products.Select(p => p.ProductName);
            foreach (var name in t1) Console.WriteLine(name);

            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var t2 = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            foreach (var x in t2) Console.WriteLine($"{x.Upper} - {x.Lower}");

            var t3 = products.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });
            foreach (var x in t3) Console.WriteLine($"{x.ProductName} - {x.Price} - {x.Category}");

            int[] arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var t4 = arr3.Select((n, i) => new { Number = n, InPlace = (n == i) });
            foreach (var x in t4) Console.WriteLine($"{x.Number}: {x.InPlace}");
            #endregion
        }
    }
}
    }
}
