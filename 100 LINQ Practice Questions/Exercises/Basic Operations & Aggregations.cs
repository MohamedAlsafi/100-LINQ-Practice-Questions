using _100_LINQ_Practice_Questions.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _100_LINQ_Practice_Questions.Exercises
{
    public static class BasicOperations_Aggregations
    {
		// Q1 → Total value of all products in stock
		public static void Q1_TotalProductValue()
		{
			var totalValue = ListGenerator.ProductList
			   .Sum(p => p.UnitPrice * p.UnitsInStock);

			Console.WriteLine($"Total value of all products in stock: {totalValue:c}");

		}

		// Q2 → First product whose price exceeds the average product price

		public static void Q2_FirstAboveAveragePrice() 
		{
			var avgPrice = ListGenerator.ProductList.Average(p => p.UnitPrice);

			var aboveAvergePrice = ListGenerator.ProductList.FirstOrDefault(p=>p.UnitPrice>avgPrice);

			Console.WriteLine($" Average price: {avgPrice:C}");
			Console.WriteLine($"First product above average: {aboveAvergePrice?.Name} ({aboveAvergePrice?.UnitPrice:C})");

		}

		// Q3 → Any inactive employees

		public static void Q3InactiveEmployees() 
		{
			bool hasInactive = ListGenerator.EmployeeList.Any(e=>!e.IsActive);
			Console.WriteLine($"Are there any inactive employees? {hasInactive}");

		}



		// Q4 → First 5 books ordered alphabetically by title


		public static void Q4_FirstFiveBooksAlphabetically() 
		{
				var firstFive = ListGenerator.BookList
				.OrderBy(b=>b.Title)
				.Take(5)
				.ToList();

			Console.WriteLine("First 5 books alphabetically:");
			foreach (var b in firstFive)
				Console.WriteLine($"- {b.Title}");
		}



		// Q5 → Unique countries of customers Q5_UniqueCustomerCountries

		public static void Q5_UniqueCustomerCountries() 
		{
			var countries = ListGenerator.CustomerList
				.Select(b=>b.Country)
				.Distinct()
				.ToList();

			Console.WriteLine("Unique customer countries:");
            foreach (var c in countries)
            {
				Console.WriteLine($"-{c}");
            }

        }

		// Q6 → Employees hired within last 3 years  

		public static void Q6_RecentHires() 
		{
			var cutOffDate = DateTime.Now.AddYears(-3);
			var recent = ListGenerator.EmployeeList
				.Where(e => e.HireDate >= cutOffDate)
				.ToList();

			Console.WriteLine("Employees hired within last 3 years:");
			foreach (var e in recent)
				Console.WriteLine($"- {e.Name} (Hired: {e.HireDate:yyyy-MM-dd})");
		}


		// Q7 → Customers with total orders > 1000 

		public static void Q7_CustomersWithHighOrders()
		{
			var result = ListGenerator.CustomerList
				.Where(c => c.Orders != null && c.Orders.Sum(c => c.Total) > 1000)
				.Select(c=> new { c.Name , TotalSpent = c.Orders.Sum(o=>o.Total) })
				.ToList();


			Console.WriteLine(" Customers with total orders > 1000:");
			foreach (var c in result)
				Console.WriteLine($"- {c.Name}: {c.TotalSpent:C}");
		}


		// Q8 → Count of unavailable books  

		public static void Q8_BooksOutOfStock()
		{
			var count = ListGenerator.BookList
				.Count(b => !b.IsAvailable || b.CopiesInStock == 0);


			Console.WriteLine($"Books out of stock or unavailable: {count}");
		}


		// Q9 → Average salary per department 

		public static void Q9_AvgSalaryByDepartment()
		{
			var avgPerDept = ListGenerator.EmployeeList
				.GroupBy(e => e.Department)
				.Select(g=> new 
				{
					Department = g.Key,
					AverageSalary = g.Average(e=>e.Salary)
				})
				.ToList();

			Console.WriteLine("Average salary by department:");
			foreach (var d in avgPerDept)
				Console.WriteLine($"- {d.Department}: {d.AverageSalary:C}");
		}

		// Q10 → Top 3 most expensive products per category  

		public static void Q10_Top3ExpensiveProductsPerCategory()
		{

			var top3 = ListGenerator.ProductList
				.GroupBy (e => e.Category)
				.Select(g=> new 
				{
					Category = g.Key,
					TopProducts = g.OrderByDescending(p=>p.UnitPrice).Take(3)
				})
				.ToList();

			Console.WriteLine("Top 3 expensive products per category:");
			foreach (var group in top3)
			{
				Console.WriteLine($"{group.Category}");
				foreach (var p in group.TopProducts)
					Console.WriteLine($"   - {p.Name} ({p.UnitPrice:C})");
			}
		}


	}
}
