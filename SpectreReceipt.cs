using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace VET_INVENTORY
{
    public static class SpectreReceipt
    {
        public static void PrintReceipt(
            string title,
            List<(string Name, int Qty, decimal Price, string Type)> items,
            decimal subtotal,
            decimal vat,
            decimal total,
            decimal payment,
            decimal change)
        {

            string transactionId = $"RCPT-{DateTime.Now:yyyyMMddHHmmss}";

            //-------------------------------------------------------------
            // HEADER (CENTERED USING RULE)
            //-------------------------------------------------------------
            var titleRule = new Rule($"[bold]{title}[/]");
            titleRule.Centered();

            var dateRule = new Rule($"{DateTime.Now:MMMM dd, yyyy hh:mm tt}");
            dateRule.LeftJustified();

           var TRANSACTION =$@"
Transaction ID:
{transactionId}
";
            var space = $@" ";
            //-------------------------------------------------------------
            // ITEM TABLE (WITH COLUMN HEADERS)
            //-------------------------------------------------------------
            var itemTable = new Table()
                .Border(TableBorder.None)
                .AddColumn(new TableColumn("[white]Item[/]").LeftAligned())
                .AddColumn(new TableColumn("[white]Qty[/]").RightAligned())
                .AddColumn(new TableColumn("[white]Unit[/]").RightAligned())
                .AddColumn(new TableColumn("[white]Total[/]").RightAligned())
                ;

            foreach (var i in items)
            {
                decimal lineTotal = i.Price * i.Qty;

                itemTable.AddRow(
                    $"{i.Name}",
                    $"{i.Qty}",
                    $"{i.Price:F2}",
                    $"{lineTotal:F2}"
                );
            }

            //-------------------------------------------------------------
            // TOTALS SECTION
            //-------------------------------------------------------------
            string totalsText =
    $@"Subtotal: {subtotal:F2}
VAT (12%): {vat:F2}
[bold]TOTAL:[/] {total:F2}
Paid: {payment:F2}
Change: {change:F2}
";


            //-------------------------------------------------------------
            // RECEIPT PANEL
            //-------------------------------------------------------------
            var fillerRule = new Rule("★");
            fillerRule.RightJustified();
            var receiptPanel = new Panel(
                new Rows(
                    titleRule,
                    new Markup(TRANSACTION),
                    dateRule,
                    new Markup(space),
                    itemTable,
                    fillerRule,
                    new Markup(totalsText),
                    fillerRule
                )
            )
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(1, 1),
                Width = 60
            };

            AnsiConsole.Write(receiptPanel);
            AnsiConsole.MarkupLine("\n[green]Thank you for visiting our clinic![/]");

            Console.ReadKey();
        }
    }
}
