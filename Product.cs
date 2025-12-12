using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class Product
    {
        private string productName;
        private string category;
        private int stock;
        private decimal price;
        private DateTime expiryDate;

        public Product(string name, string category, int stock, decimal price, DateTime expiry)
        {
            this.productName = name;
            this.category = category;
            this.stock = stock;
            this.price = price;
            this.expiryDate = expiry;
        }

        public string ProductName { get { return productName; } set { productName = value; } }
        public string Category { get { return category; } set { category = value; } }
        public int Stock { get { return stock; } set { stock = value; } }

        public decimal Price { get { return price; } set { price = value; } }
        public DateTime ExpiryDate { get { return expiryDate; } set { expiryDate = value; } }


        public void Stockuse(int amount)
        {
            if (amount <= 0)
            {
                AnsiConsole.MarkupLine("[red]Invalid amount.Must be greater than 0.[/]");
                return;
            }

            if (amount > stock)
            {
                AnsiConsole.MarkupLine("[orange]Not enough stock available[/]");
            }
            else
            {
                stock -= amount;
                Console.WriteLine($"{amount} units used. Remaining stock: {stock}");
            }
        }
        public void DisplayInfo()
        {
            var table = new Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn(new TableColumn("[yellow]Product[/]").Centered());
            table.AddColumn(new TableColumn("[green] Category[/]").Centered());
            table.AddColumn(new TableColumn("[cyan]Stock[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Price (₱)[/]").Centered());
            table.AddColumn(new TableColumn("[magenta]Expiry Date[/]").Centered());

            string expiryDisplay = expiryDate == DateTime.MaxValue
                ? " "
                : expiryDate.ToString("dd/MM/yyyy");

            table.AddRow(
                productName,
                category,
                stock.ToString(),
                $"₱{price:F2}",
                expiryDisplay
                );
            AnsiConsole.Write(table);
        }
    }
}
