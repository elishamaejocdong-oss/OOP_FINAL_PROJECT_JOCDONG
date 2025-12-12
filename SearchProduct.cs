using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class SearchProduct
    {
        public static Product FindbyName(List<Product> products, string name)
        {
            if (products == null || products.Count == 0)
            {
                Console.WriteLine("No products available.");
                return null;
            }

            var found = products.Find(p => p.ProductName.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                Console.WriteLine($"Product '{name} not found.");
                return null;
            }
            var table = new Spectre.Console.Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn(new TableColumn("[yellow]Product[/]").Centered());
            table.AddColumn(new TableColumn("[green] Category[/]").Centered());
            table.AddColumn(new TableColumn("[cyan]Stock[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Price (₱)[/]").Centered());
            table.AddColumn(new TableColumn("[magenta]Expiry Date[/]").Centered());

            table.AddRow(
                found.ProductName,
                found.Category,
                found.Stock.ToString(),
                $"₱{found.Price:F2}",
                found.ExpiryDate.ToString("dd/MM/yyyy")
                );
            AnsiConsole.Write(table);
            return found;
        }

        public static List<Product> SearchByCategory(List<Product> products, string category)
        {
            if (products == null || products.Count == 0)
            {
                Console.WriteLine("No products available.");
                return new List<Product>();
            }

            var results = products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine($"No products found in category '{category}'");
            }
            else
            {
                var table = new Spectre.Console.Table();
                table.Expand();
                table.Border(TableBorder.Rounded);
                table.AddColumn(new TableColumn("[yellow]Product[/]").Centered());
                table.AddColumn(new TableColumn("[green] Category[/]").Centered());
                table.AddColumn(new TableColumn("[cyan]Stock[/]").Centered());
                table.AddColumn(new TableColumn("[blue]Price (₱)[/]").Centered());
                table.AddColumn(new TableColumn("[magenta]Expiry Date[/]").Centered());

                foreach (var p in results)
                {
                    table.AddRow(
                        p.ProductName,
                        p.Category,
                        p.Stock.ToString(),
                        $"₱{p.Price:F2}",
                        p.ExpiryDate.ToString("dd/MM/yyyy")
                        );
                        if (p.ExpiryDate < DateTime.Now)
                        {
                            AnsiConsole.MarkupLine($"[red]{p.ProductName} is expired, please remove from inventory list and check storage room.[/]");
                        }
                }
                AnsiConsole.Write(table);
            }
            return results;
        }
    }

}
