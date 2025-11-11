using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _100_LINQ_Practice_Questions.Model
{
	public class Employee
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public Department Department { get; set; }
		public decimal Salary { get; set; }
		public int YearsOfExperience { get; set; }
		public bool IsRemote { get; set; }
		public DateTime HireDate { get; set; }
		public int? ManagerId { get; set; }
		public bool IsActive { get; set; }

		public override string ToString()
		{
			return $"ID: {Id}, " +
				   $"Name: {Name}, " +
				   $"Department: {Department.ToString() ?? "N/A"}, " +
				   $"Salary: {Salary:C}, " +
				   $"Experience: {YearsOfExperience} yrs, " +
				   $"Remote: {IsRemote}, " +
				   $"Hire Date: {HireDate:yyyy-MM-dd}, " +
				   $"Manager ID: {(ManagerId.HasValue ? ManagerId.Value.ToString() : "None")}, " +
				   $"Active: {IsActive}";
		}
	}
}
