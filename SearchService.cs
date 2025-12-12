using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class SearchService
    {
        public static Service FindByName(List<Service> services, string name)
        {
            if (services == null || services.Count == 0)
            {
                Console.WriteLine("no services available.");
                return null;
            }
            var found = services.Find(s => s.ServiceName.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                Console.WriteLine($"Service '{name}' not found.");
                return null;
            }

            var table = new Spectre.Console.Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn(new TableColumn("[yellow]Service Name[/]").Centered());
            table.AddColumn(new TableColumn("[green] Fee (₱)[/]").Centered());
            table.AddRow(
                found.ServiceName,
                $"₱{found.Fee:F2}"
                );
            AnsiConsole.Write(table);
            return found;
        }

        public static List<Service> SearchByPriceRange(List<Service> services, decimal min, decimal max)
        {
            if (services == null || services.Count == 0)
            {
                Console.WriteLine("No services available.");
                return new List<Service>();
            }

            var results = services.Where(s => s.Fee >= min && s.Fee <= max).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine($"No services found withing ₱{min:F2} - ₱{max:F2}: ");
                foreach (var s in results)
                    Console.WriteLine($"-{s.ServiceName}: ₱{s.Fee:F2}");
            }
            else
            {
                var table = new Spectre.Console.Table();
                table.Expand();
                table.Border(TableBorder.Rounded);
                table.AddColumn(new TableColumn("[yellow]Service Name[/]").Centered());
                table.AddColumn(new TableColumn("[green] Fee (₱)[/]").Centered());
                foreach (var s in results)
                {
                    table.AddRow(
                        s.ServiceName,
                        $"₱{s.Fee:F2}"
                        );
                }
                AnsiConsole.Write(table);
            }
            return results;
        }
    }
}
