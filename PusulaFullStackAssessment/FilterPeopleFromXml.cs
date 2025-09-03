using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

namespace Pusula.Assessment
{
    public static partial class Solutions
    {
        public static string FilterPeopleFromXml(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
            {
                var empty = new { Names = Array.Empty<string>(), TotalSalary = 0m, AverageSalary = 0m, MaxSalary = 0m, Count = 0 };
                return JsonSerializer.Serialize(empty);
            }

            var doc = XDocument.Parse(xmlData);
            var threshold = new DateTime(2019, 1, 1);

            var q = doc.Descendants("Person")
                       .Select(p =>
                       {
                           var name = (string)p.Element("Name") ?? "";
                           int.TryParse((string)p.Element("Age"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var age);
                           var dept = (string)p.Element("Department") ?? "";
                           decimal.TryParse((string)p.Element("Salary"), NumberStyles.Number, CultureInfo.InvariantCulture, out var sal);
                           DateTime.TryParse((string)p.Element("HireDate"), CultureInfo.InvariantCulture, DateTimeStyles.None, out var hire);

                           return new { name, age, dept, sal, hire };
                       })
                       .Where(x => x.age > 30
                                   && string.Equals(x.dept, "IT", StringComparison.OrdinalIgnoreCase)
                                   && x.sal > 5000m
                                   && x.hire < threshold)
                       .ToList();

            var names = q.Select(x => x.name).OrderBy(n => n).ToArray();
            decimal total = q.Sum(x => x.sal);
            decimal avg = q.Count > 0 ? Math.Round(q.Average(x => x.sal), 2) : 0m;
            decimal max = q.Count > 0 ? q.Max(x => x.sal) : 0m;

            var result = new
            {
                Names = names,
                TotalSalary = total,
                AverageSalary = avg,
                MaxSalary = max,
                Count = q.Count
            };

            return JsonSerializer.Serialize(result);
        }
    }
}
