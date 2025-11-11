using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _100_LINQ_Practice_Questions.Model
{
	public class Product
	{
		public long Id { get; set; }
		public string? Name { get; set; }
		public string? Category { get; set; }
		public decimal UnitPrice { get; set; }
		public int UnitsInStock { get; set; }

		public override string ToString()
			=> $"Id:{Id}, Name:{Name}, Category:{Category}, UnitPrice:{UnitPrice}, UnitsInStock:{UnitsInStock}";
	}
}
