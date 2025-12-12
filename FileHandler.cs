using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace VET_INVENTORY
{
    public static class FileHandler
    {
        // Base directory (project root / Data folder)
        public static readonly string ProjectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
        public static readonly string BasePath = Path.Combine(ProjectRoot, "Data");

        // Unified storage files (One file per category)
        private static readonly string unifiedProducts = Path.Combine(BasePath, "Products.txt");
        private static readonly string unifiedOwners = Path.Combine(BasePath, "Owners.txt");
        private static readonly string unifiedServices = Path.Combine(BasePath, "Services.txt");
        private static readonly string usersPath = Path.Combine(BasePath, "Users.txt");

        // Existing paths
        public static readonly string SalesPath = Path.Combine(BasePath, "Sales");

        static FileHandler()
        {
            Directory.CreateDirectory(BasePath);
            Directory.CreateDirectory(SalesPath);
        }

        public static void SaveUsers(List<User> users)
        {
            using (StreamWriter sw = new StreamWriter(usersPath, false))
            {
                foreach (var u in users)
                    sw.WriteLine($"{u.Username}|{(u is Admin ? "Admin" : "Staff")}|{GetPassword(u)}");
            }
        }

        public static List<User> LoadUsers(VeterinarySystem system)
        {
            List<User> list = new List<User>();
            if (!File.Exists(usersPath)) return list;

            foreach (var line in File.ReadAllLines(usersPath))
            {
                try
                {
                    var parts = line.Split('|');
                    if (parts.Length != 3) continue;

                    string username = parts[0];
                    string role = parts[1];
                    string password = parts[2];

                    if (role == "Admin") list.Add(new Admin(username, password, system));
                    else list.Add(new Staff(username, password, system));
                }
                catch { }
            }
            return list;
        }

        private static string GetPassword(User user)
        {
            var field = typeof(User).GetField("password",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);

            return field?.GetValue(user)?.ToString() ?? "";
        }

        public static void SaveProducts(List<Product> products)
        {
            using (StreamWriter sw = new StreamWriter(unifiedProducts, false))
            {
                foreach (var p in products)
                {
                    string expiryForFile = p.ExpiryDate == DateTime.MaxValue ? "" : p.ExpiryDate.ToString("yyyy-MM-dd");
                    sw.WriteLine($"{p.ProductName}|{p.Category}|{p.Stock}|{p.Price}|{expiryForFile}");
                }
            }
        }

        public static List<Product> LoadProducts()
        {
            List<Product> products = new List<Product>();
            if (!File.Exists(unifiedProducts)) return products;

            foreach (var line in File.ReadAllLines(unifiedProducts))
            {
                try
                {
                    var parts = line.Split('|');
                    if (parts.Length != 5) continue;

                    string expiryRaw = parts[4];
                    DateTime expiry;

                    if (string.IsNullOrWhiteSpace(expiryRaw))
                        expiry = DateTime.MaxValue;    // Restore blank expiry
                    else
                        expiry = DateTime.Parse(expiryRaw);

                    products.Add(new Product(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        decimal.Parse(parts[3]),
                        expiry
                    ));
                }
                catch
                {
                    // Skip invalid lines silently
                }
            }

            return products;
        }



        // ============================================
        // OWNERS (one file: Owners.txt)
        // ============================================
        public static void SaveOwners(List<Owner> owners)
        {
            using (StreamWriter sw = new StreamWriter(unifiedOwners, false))
            {
                foreach (var o in owners)
                {
                    sw.WriteLine($"Owner: {o.NameOwner}");
                    sw.WriteLine($"Contact: {o.ContactNumber}");

                    foreach (var pet in o.Pets)
                        sw.WriteLine($"Pet: {pet.AnimalName}|{pet.Species}|{pet.Age}");

                    sw.WriteLine("---"); // separator
                }
            }
        }

        public static List<Owner> LoadOwners()
        {
            List<Owner> owners = new List<Owner>();
            if (!File.Exists(unifiedOwners)) return owners;

            Owner current = null;

            foreach (var line in File.ReadAllLines(unifiedOwners))
            {
                if (line.StartsWith("Owner:"))
                {
                    // Save the previous owner before starting next one
                    if (current != null) owners.Add(current);
                    current = new Owner(line.Substring(6).Trim(), "");
                }
                else if (line.StartsWith("Contact:"))
                {
                    if (current != null)
                        current.ContactNumber = line.Substring(8).Trim();
                }
                else if (line.StartsWith("Pet:"))
                {
                    if (current != null)
                    {
                        var parts = line.Substring(4).Split('|');
                        current.AddPet(new Animal(parts[0], parts[1], int.Parse(parts[2])));
                    }
                }
                else if (line.StartsWith("---"))
                {
                    if (current != null)
                    {
                        owners.Add(current);
                        current = null;
                    }
                }
            }

            // Handle last owner if file doesn't end with ---
            if (current != null) owners.Add(current);

            return owners;
        }


        // ============================================
        // SERVICES (one file: Services.txt)
        // ============================================
        public static void SaveServices(List<Service> services)
        {
            using (StreamWriter sw = new StreamWriter(unifiedServices, false))
            {
                foreach (var s in services)
                    sw.WriteLine($"{s.ServiceName}|{s.Fee}");
            }
        }

        public static List<Service> LoadServices()
        {
            List<Service> services = new List<Service>();
            if (!File.Exists(unifiedServices)) return services;

            foreach (var line in File.ReadAllLines(unifiedServices))
            {
                try
                {
                    var parts = line.Split('|');
                    if (parts.Length != 2) continue;

                    services.Add(new Service(parts[0], decimal.Parse(parts[1])));
                }
                catch { }
            }

            return services;
        }


        // ============================================
        // SALES (unchanged)
        // ============================================
        public static void SaveSale(SaleRecord sale)
        {
            Directory.CreateDirectory(SalesPath);
            string fileName = Path.Combine(SalesPath, $"{sale.Date:yyyy}.csv");

            bool exists = File.Exists(fileName);

            using (StreamWriter sw = new StreamWriter(fileName, true))
            {
                if (!exists)
                    sw.WriteLine("Date,Item,Quantity,TotalAmount");

                sw.WriteLine($"{sale.Date:yyyy-MM-dd HH:mm},{sale.Item},{sale.Quantity},{sale.TotalAmount}");
            }
        }

        public static List<SaleRecord> LoadSales()
        {
            List<SaleRecord> sales = new List<SaleRecord>();
            if (!Directory.Exists(SalesPath)) return sales;

            foreach (var file in Directory.GetFiles(SalesPath, "*.csv"))
            {
                foreach (var line in File.ReadAllLines(file).Skip(1))
                {
                    try
                    {
                        var parts = line.Split(',');
                        sales.Add(new SaleRecord(
                            DateTime.Parse(parts[0]),
                            parts[1],
                            int.Parse(parts[2]),
                            decimal.Parse(parts[3])
                        ));
                    }
                    catch { }
                }
            }

            return sales;
        }


        
        public static string SaveReceipt(string customer, List<(string Name, int Qty, decimal Price, string Type)> items, decimal vatRate)
        {
            Directory.CreateDirectory(BasePath);

            string unifiedReceiptFile = Path.Combine(BasePath, "Receipts.txt");

            var sb = new StringBuilder();
            sb.AppendLine("===== RECEIPT =====");
            sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Customer: {customer}");
            sb.AppendLine(new string('-', 60));
            sb.AppendLine(string.Format("{0,-30} {1,5} {2,12} {3,12}", "Item", "Qty", "Price", "Subtotal"));
            sb.AppendLine(new string('-', 60));

            decimal subtotal = 0;

            foreach (var i in items)
            {
                decimal lineTotal = i.Price * i.Qty;
                subtotal += lineTotal;

                sb.AppendLine(string.Format("{0,-30} {1,5} {2,12} {3,12}",
                    i.Name, i.Qty, $"₱{i.Price:F2}", $"₱{lineTotal:F2}"
                ));
            }

            decimal vat = Math.Round(subtotal * vatRate, 2);
            decimal total = subtotal + vat;

            sb.AppendLine(new string('-', 60));
            sb.AppendLine($"Subtotal: ₱{subtotal:F2}");
            sb.AppendLine($"VAT ({vatRate * 100}%): ₱{vat:F2}");
            sb.AppendLine($"TOTAL: ₱{total:F2}");
            sb.AppendLine("===== END RECEIPT =====");
            sb.AppendLine(); // spacing

            // Append receipt to unified file
            File.AppendAllText(unifiedReceiptFile, sb.ToString());

            // Display receipt in console
            var table = new Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn("Item");
            table.AddColumn("Qty");
            table.AddColumn("Unit Price");
            table.AddColumn("Subtotal");

            foreach (var i in items)
                table.AddRow(i.Name, i.Qty.ToString(), $"₱{i.Price:F2}", $"₱{(i.Price * i.Qty):F2}");

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine($"[yellow]Subtotal:[/] ₱{subtotal:F2}");
            AnsiConsole.MarkupLine($"[yellow]VAT ({vatRate * 100}%):[/] ₱{vat:F2}");
            AnsiConsole.MarkupLine($"[bold yellow]TOTAL:[/] ₱{total:F2}");

            // Log sales
            foreach (var i in items)
            {
                SaveSale(new SaleRecord(DateTime.Now, i.Name, i.Qty, i.Price * i.Qty));
            }

            return unifiedReceiptFile;
        }
    }
}
