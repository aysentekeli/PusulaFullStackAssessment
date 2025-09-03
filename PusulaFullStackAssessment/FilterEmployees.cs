using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Pusula.Assessment
{
    public static partial class Solutions
    {
        public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
        {
            if (employees == null)
            {
                var empty = new { Names = Array.Empty<string>(), TotalSalary = 0m, AverageSalary = 0m, MinSalary = 0m, MaxSalary = 0m, Count = 0 };
                return JsonSerializer.Serialize(empty);
            }

            var after = new DateTime(2017, 12, 31);

            var filtered = employees
                .Where(e => e.Age >= 25 && e.Age <= 40)
                .Where(e => string.Equals(e.Department, "IT", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(e.Department, "Finance", StringComparison.OrdinalIgnoreCase))
                .Where(e => e.Salary >= 5000m && e.Salary <= 9000m)
                .Where(e => e.HireDate > after)
                .ToList();

            var orderedNames = filtered
                .Select(e => e.Name ?? "")
                .OrderByDescending(n => n.Length)
                .ThenBy(n => n)
                .ToArray();

            decimal total = filtered.Sum(e => e.Salary);
            decimal avg = filtered.Count > 0 ? Math.Round(filtered.Average(e => e.Salary), 2) : 0m;
            decimal min = filtered.Count > 0 ? filtered.Min(e => e.Salary) : 0m;
            decimal max = filtered.Count > 0 ? filtered.Max(e => e.Salary) : 0m;

            var result = new
            {
                Names = orderedNames,
                TotalSalary = total,
                AverageSalary = avg,
                MinSalary = min,
                MaxSalary = max,
                Count = filtered.Count
            };

            return JsonSerializer.Serialize(result);
        }
    }
}
