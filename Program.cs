using Spectre.Console;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using VET_INVENTORY;

namespace VET_INVENTORY
{

    interface IStaff
    {
        void ManagePatients();
        void UpdateStockNum();
    }

    interface IAdmin
    {
        void ManageProducts();
        void ManageServices();
    }

    public class VeterinarySystem
    {
        private List<Product> inventory = new List<Product>();
        private List<Owner> owners = new List<Owner>();
        private List<User> registeredUsers = new List<User>();
        private List<Service> services = new List<Service>();
        private List<SaleRecord> sales = new List<SaleRecord>();
        private User currentUser;
        private const decimal DefaultVAT = 0.12m;

        public VeterinarySystem()
        {
            inventory = FileHandler.LoadProducts() ?? new List<Product>();
            owners = FileHandler.LoadOwners() ?? new List<Owner>();
            services = FileHandler.LoadServices() ?? new List<Service>();
            sales = FileHandler.LoadSales() ?? new List<SaleRecord>();
            registeredUsers = FileHandler.LoadUsers(this);
        }
        public List<Product> GetInventory()
        {
            return inventory;
        }

        public List<Service> GetServices()
        {
            return services;
        }


        public void DrawHeader(string title = "VETERINARY INVENTORY SYSTEM")
        {
            Console.Clear();
            int width = Console.WindowWidth;
            string headerLine = "╔" + new string('═', width - 2) + "╗";
            string headerTitle = "║" + CenterText(title, width- 2) + "║";
            string headerBottom = "╚" + new string('═', width - 2) + "╝";

            Console.WriteLine(headerLine);
            Console.WriteLine(headerTitle);
            Console.WriteLine(headerBottom);
            Console.WriteLine();
        }

        public string CenterText(string text, int width)
        {
            if (text.Length >= width)
                return text.Substring(0, width);

            int leftPadding = (width - text.Length) / 2;
            int rightPadding = width - text.Length - leftPadding;
            return new string(' ', leftPadding) + text + new string(' ', rightPadding);
        }

        public void Start()
        {
            int choice = 0;
            do
            {
                DrawHeader("MAIN MENU - VETERINARY INVENTORY SYSTEM");
                Console.WriteLine("[1] Register Account");
                Console.WriteLine("[2] Login");
                Console.WriteLine("[3] Exit");
                Console.Write("Enter choice: ");
                try
                {
                    choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Register();
                            break;
                        case 2:
                            Login();
                            break;
                        case 3:
                            Console.WriteLine("Exiting...");
                            return;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Please enter a number!");
                }
            } while (choice != 3);
        }
        private void Register()
        {
            DrawHeader(" USER REGISTRATION ");
            Console.Write("Create username (format: name_staff or name_admin): ");
            string user = Console.ReadLine();

            if (!Regex.IsMatch(user, @"^[a-zA-Z]+_(staff|admin)$")) //john_staff or mary_admin
            {
                AnsiConsole.MarkupLine("[red]Invalid Format! Must follow name_staff or name_admin[/]");
                Console.ReadKey();
                return;
            }

            if (registeredUsers.Exists(u => u.Username == user))
            {
                AnsiConsole.MarkupLine("[orange]Username already exists[/]");
                Console.ReadKey();
                return;
            }
            Console.Write("Enter password: ");
            string pass = Console.ReadLine();

            if (user.EndsWith("_staff"))
            {
                registeredUsers.Add(new Staff(user, pass, this));
            }
            else
            {
                registeredUsers.Add(new Admin(user, pass, this));
            }
            Console.WriteLine($"Account '{user}' registered successfully");

            FileHandler.SaveUsers(registeredUsers);

            Console.WriteLine("User account has been saved. Press any key to return...");
            Console.ReadKey();

            Console.Clear();
        }

        private void Login()
        { 
            Console.Clear();
            DrawHeader("LOGIN");
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            User found = registeredUsers.Find(u => u.Username == username);
            if (found == null)
            {
                Console.WriteLine("User not found!");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter password: ");
            string pass = Console.ReadLine();

            bool valid = (found.Password == pass);

            if (valid)
            {
                currentUser = found;

                Console.Clear();
                Console.WriteLine("Login successful! Press any key to continue...");
                Console.ReadKey();

                if (found is Staff s)
                {
                    StaffMenu(s);
                    return;
                }
                else if (found is Admin a)
                {
                    AdminMenu(a);
                    return;
                }
            }
            else
            {
                Console.WriteLine("Incorrect password!");
                Console.ReadKey();
            }
        }

        public static void CheckExpiredProductsWarning()
        {
            // Load your inventory list here if needed
            // For example:
            // var inventory = FileHandler.LoadInventory();
            var inventory = FileHandler.LoadProducts();

            var expired = inventory.Where(p => p.ExpiryDate < DateTime.Now).ToList();

            if (expired.Count > 0)
            {
                var panelText = "[red]WARNING: EXPIRED PRODUCTS DETECTED![/]\n";

                foreach (var item in expired)
                {
                    panelText += $"[white]- {item.ProductName} (expired {item.ExpiryDate:dd/MM/yyyy})[/]\n";
                }
                foreach(var item in expired)
                {
                    AnsiConsole.MarkupLine($"[red]{item.ProductName} is expired, please remove from inventory list and check storage room.[/]");
                }
                var panel = new Spectre.Console.Panel(panelText);
                panel.Border = Spectre.Console.BoxBorder.Double;
                panel.BorderStyle = Spectre.Console.Style.Parse("red bold");
                panel.Padding = new Spectre.Console.Padding(2, 1);
                panel.Header = new Spectre.Console.PanelHeader("⚠ EXPIRED PRODUCT ALERT ⚠", Justify.Center);

                AnsiConsole.Clear();
                AnsiConsole.Write(panel);
                AnsiConsole.MarkupLine("\nPress [yellow]ENTER[/] to continue...");
                Console.ReadLine();
            }
        }
        private void StaffMenu(Staff staff)
        {
            int choice = 0;

            do
            {
                DrawHeader("STAFF MENU");
                Console.WriteLine("[1] Manage Patients");
                Console.WriteLine("[2] Search Products");
                Console.WriteLine("[3] Search Services");
                Console.WriteLine("[4] Checkout");
                Console.WriteLine("[5] Logout");
                Console.Write("Enter choice: ");
                try
                {
                    choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            staff.ManagePatients();
                            break;
                        case 2:
                            staff.SearchProductMenu();
                            break;
                        case 3:
                            staff.SearchServiceMenu();
                            break;
                        case 4:
                            Checkout();
                            break;
                        case 5:
                            Console.WriteLine("Logging out...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Enter a valid number!");
                }
            } while (choice != 5);
        }
        private void AdminMenu(Admin admin)
        {
            int choice = 0;
            do
            {
                DrawHeader("ADMIN MENU");
                Console.WriteLine("[1] Manage Products");
                Console.WriteLine("[2] Manage Services");
                Console.WriteLine("[3] View Sales Report");
                Console.WriteLine("[4] Logout");
                Console.Write("Enter choice: ");
                try
                {
                    choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            CheckExpiredProductsWarning();
                            admin.ManageProducts();
                            break;
                        case 2:
                            admin.ManageServices();
                            break;
                        case 3:
                            ViewSalesReports();
                            break;
                        case 4:
                            Console.WriteLine("Logging out...");
                            break;
                        default:
                            Console.WriteLine("Invalid Choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Enter a valid number!");
                }
            } while (choice != 4);
        }
        public void AddProduct()
        {
            DrawHeader("ADD PRODUCT");
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            Console.Write("Enter category: ");
            string cat = Console.ReadLine();

            int qty = 0;
            DateTime expiry;
            try
            {
                Console.Write("Enter stock quantity (must be whole number): ");
                qty = int.Parse(Console.ReadLine());

                Console.Write("Enter product price (₱): ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Enter expiry date (YYYY-MM-DD) or leave blank if not applicable: ");
                string expiryInput = Console.ReadLine(); 

                if (string.IsNullOrWhiteSpace(expiryInput))
                {
                    expiry = DateTime.MaxValue; 
                }
                else
                {
                    expiry = DateTime.Parse(expiryInput);
                }

                Product newProduct = new Product(name, cat, qty, price, expiry);
                inventory.Add(newProduct);
                FileHandler.SaveProducts(inventory);

                Console.WriteLine("Product successfully added! Details: ");
                newProduct.DisplayInfo();
                Console.ReadKey();
                DisplayInventory();
            }
            catch (FormatException)
            {
                Console.WriteLine("\n Error: Invalid input format detected. Ensure stock is a whole number and date is YYYY-MM-DD.");
                Console.WriteLine("Press any key to return to the Admin Menu...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n An unexpected error occurred: {ex.Message}");
                Console.WriteLine("Press any key to return to the Admin Menu...");
                Console.ReadKey();
            }
        }

        public void DisplayInventory()
        {
            DrawHeader("CURRENT INVENTORY");

            if (inventory.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No item in inventory as of the moment...[/]");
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

                foreach (var product in inventory)
                {
                    string expiryDisplay =
                    product.ExpiryDate == DateTime.MaxValue ? "⬛" : product.ExpiryDate.ToString("dd/MM/yyyy");
                    bool isExpired = product.ExpiryDate < DateTime.Now;

                    string productName = isExpired
                        ? $"[red]{product.ProductName}[/]"
                        : product.ProductName;

                    string category = isExpired
                        ? $"[red]{product.Category}[/]"
                        : product.Category;

                    string stock = isExpired
                        ? $"[red]{product.Stock}[/]"
                        : product.Stock.ToString();

                    string price = isExpired
                        ? $"[red] {product.Price}[/]"
                        : product.Price.ToString();

                    string expiry = isExpired
                        ? $"[red]{product.ExpiryDate:dd/MM/yyyy}[/]"
                        : expiryDisplay;

                    table.AddRow(productName, category, stock, price, expiry);
                }
                AnsiConsole.Write(table);
            }
            Console.ReadKey();
        }

        public void DisplayAllInformation()
        {
            DrawHeader("ALL REGISTERED PATIENTS");
            if (owners.Count == 0)
            {
                Console.WriteLine("No owner or anila registered yet. ");
                Console.ReadKey();
            }
            var table = new Spectre.Console.Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn(new TableColumn("[yellow]Owner Name[/]").Centered());
            table.AddColumn(new TableColumn("[green]Contact Number[/]").Centered());
            table.AddColumn(new TableColumn("[cyan]Pets Registered[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Species[/]").Centered());
            table.AddColumn(new TableColumn("[magenta]Age[/]").Centered());

            foreach (var owner in owners)
            {
                if (owner.Pets.Count == 0)
                {
                    table.AddRow(owner.NameOwner, owner.ContactNumber, "-", "-", "-");
                }
                else
                {
                    for (int i = 0; i < owner.Pets.Count; i++)
                    {
                        var pet = owner.Pets[i];
                        if (i == 0)
                        {
                            table.AddRow(owner.NameOwner, owner.ContactNumber, pet.AnimalName, pet.Species, pet.Age.ToString());
                        }
                        else
                        {
                            table.AddRow("███", "███", pet.AnimalName, pet.Species, pet.Age.ToString());
                        }
                    }
                }
            }
            AnsiConsole.Write(table);
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        public void EditPatientInfo()
        {
            DrawHeader("EDIT OWNER INFORMTAION");
            Console.WriteLine("Search owner's name: ");
            string ownerName = Console.ReadLine();

            Owner foundOwner = owners.Find(o => o.NameOwner.Equals(ownerName, StringComparison.OrdinalIgnoreCase));

            if (foundOwner == null)
            {
                Console.WriteLine("Owner not found!");
                Console.ReadKey();
                return;
            }

            int choice = 0;
            do
            {
                DrawHeader($"EDITING OWNER: {foundOwner.NameOwner}");
                foundOwner.DisplayOwnerInfo();

                Console.WriteLine("\n[1] Edit Owner Contact Number");
                Console.WriteLine("[2] Edit Pet Information");
                Console.WriteLine("[3] Return to Patient Management Menu");
                Console.Write("Enter choice: ");

                try
                {
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input)) continue;
                    choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Enter new contact number: ");
                            foundOwner.ContactNumber = Console.ReadLine();
                            Console.WriteLine("Owner contact updated successfully!");
                            Console.ReadKey();
                            break;
                        case 2:
                            EditPet(foundOwner);
                            break;
                        case 3:
                            Console.WriteLine("Exiting edit menu...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                    FileHandler.SaveOwners(owners);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a number!");
                    Console.ReadKey();
                }
            } while (choice != 3);
        }

        private void EditPet(Owner owner)
        {
            if (owner.Pets.Count == 0)
            {
                Console.WriteLine("No pets registered for this owner. ");
                Console.ReadKey();
                return;
            }
            Console.Write("Enter the name of the pet to edit: ");
            string petName = Console.ReadLine();

            Animal foundPet = owner.Pets.Find(p => p.AnimalName.Equals(petName, StringComparison.OrdinalIgnoreCase));

            if (foundPet == null)
            {
                Console.WriteLine("Pet not found for this owner. ");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nEditing Pet: {foundPet.AnimalName}");
            Console.WriteLine("[1] Edit Name");
            Console.WriteLine("[2] Edit Age");
            Console.Write("Enter choice");

            if (int.TryParse(Console.ReadLine(), out int petChoice))
            {
                try
                {
                    switch (petChoice)
                    {
                        case 1:
                            Console.WriteLine("Enter new pet name: ");
                            foundPet.AnimalName = Console.ReadLine();
                            Console.WriteLine("Pet name updated.");
                            break;
                        case 2:
                            Console.Write("Enter new age: ");
                            foundPet.Age = int.Parse(Console.ReadLine());
                            Console.WriteLine("Pet age updated.");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. ");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input!");
                }
                Console.ReadKey();
            }
        }

        public void EditProductInfo()
        {
            DrawHeader("EDIT PRODUCT INFORMATION");
            Console.Write("Enter product name to edit: ");
            string name = Console.ReadLine();

            Product found = inventory.Find(p => p.ProductName.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                Console.WriteLine("Product not found!");
                Console.ReadKey();
                return;
            }

            int choice = 0;
            do
            {
                DrawHeader($"EDITING: {found.ProductName}");
                found.DisplayInfo();

                Console.WriteLine("\n[1] Edit Name");
                Console.WriteLine("[2] Edit Category");
                Console.WriteLine("[3] Edit Stock Quantity");
                Console.WriteLine("[4] Edit Expiry Date");
                Console.WriteLine("[5] Edit Price");
                Console.WriteLine("[6] Return to Admin Menu");
                Console.Write("Enter choice: ");

                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    try
                    {
                        switch (choice)
                        {
                            case 1:
                                Console.Write("Enter new name: ");
                                found.ProductName = Console.ReadLine();
                                Console.WriteLine($"\nProduct name updated to: {found.ProductName}");
                                break;

                            case 2:
                                Console.Write("Enter new category: ");
                                found.Category = Console.ReadLine();
                                Console.WriteLine($"\nProduct category updated to: {found.Category}");
                                break;

                            case 3:
                                Console.Write("Enter new stock quantity: ");
                                int newStock = int.Parse(Console.ReadLine());

                                if (newStock < 0)
                                {
                                    Console.WriteLine("\nStock quantity cannot be negative. Update cancelled.");
                                }
                                else
                                {
                                    found.Stock = newStock;
                                    Console.WriteLine($"\nStock updated. New quantity: {found.Stock}");
                                }
                                break;

                            case 4:
                                Console.Write("Enter new expiry date (YYYY-MM-DD): ");
                                found.ExpiryDate = DateTime.Parse(Console.ReadLine());
                                Console.WriteLine($"\nExpiry date updated to: {found.ExpiryDate.ToString("dd/MM/yyyy")}");
                                break;
                            case 5:
                                Console.Write("Enter new price (₱): ");
                                found.Price = decimal.Parse(Console.ReadLine());
                                Console.WriteLine($"Price updated to ₱{found.Price:F2}");
                                break;
                            case 6:
                                Console.WriteLine("Exiting edit menu...");
                                break;
                            default:
                                Console.WriteLine("Invalid choice!");
                                break;
                        }
                        FileHandler.SaveProducts(inventory); 
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid format entered. Try again.");
                    }
                    if (choice != 6) ;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.ReadKey();
                }
            } while (choice != 6);
        }

        public void AddOwnerandAnimal()
        {
            DrawHeader("PATIENT MANAGEMENT");
            Console.Write("Enter owner's name: ");
            string ownerName = Console.ReadLine();

            Owner existingOwner = owners.Find(o => o.NameOwner.Equals(ownerName, StringComparison.OrdinalIgnoreCase));
            //'john'= 'John'
            Owner currentOwner;

            if (existingOwner != null)
            {
                currentOwner = existingOwner;
                Console.WriteLine($"\nOwner '{ownerName}' found. Proceeding to add a new pet to this account.");
                currentOwner.DisplayOwnerInfo();
            }
            else
            {
                Console.Write("Owner not found. Enter contact number to register new owner: ");
                string contact = Console.ReadLine();
                currentOwner = new Owner(ownerName, contact);
                owners.Add(currentOwner);
            }

            Console.Write("Enter pet's name: ");
            string petName = Console.ReadLine();
            Console.Write("Enter species: ");
            string species = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());

            Animal pet = new Animal(petName, species, age);
            currentOwner.AddPet(pet);
            FileHandler.SaveOwners(owners);
            Console.WriteLine($"\nNew Owner '{ownerName}' registered successfully.");
            Thread.Sleep(3000);
        }
        public void DeleteProduct()
        {
            DrawHeader("DELETE PRODUCT");

            if (inventory.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No items available to delete.[/]");
                AnsiConsole.MarkupLine("[gray]Press any key to return...[/]");
                Console.ReadKey();
                return;
            }

            
            DisplayInventory();

            AnsiConsole.Markup("Enter the [yellow]Product Name[/] to delete: ");
            string productName = Console.ReadLine();


            var product = inventory.FirstOrDefault(p =>
                p.ProductName.Equals(productName, StringComparison.OrdinalIgnoreCase));

            if (product == null)
            {
                AnsiConsole.MarkupLine($"[red]Product '{productName}' not found.[/]");
                AnsiConsole.MarkupLine("[gray]Press any key to return...[/]");
                Console.ReadKey();
                return;
            }


            var confirm = AnsiConsole.Confirm($"Are you sure you want to delete [yellow]{product.ProductName}[/]?");
            if (confirm)
            {
                // 1. Remove from the local list
                inventory.Remove(product);

                // 2. Overwrite the Products.txt file with the updated list
                FileHandler.SaveProducts(inventory);

                AnsiConsole.MarkupLine($"[green]'{product.ProductName}' has been successfully deleted from memory and storage![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[gray]Deletion canceled.[/]");
            }
            string filePath = Path.Combine(@"C:\Users\Ella\Documents\COLLEGE!!!\FINAL PROJ OOP", $"{product.ProductName}.txt");
            if (File.Exists(filePath)) File.Delete(filePath);
            AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
            Console.ReadKey();
        }

        public void ShowServices()
        {
            DrawHeader("ALL SERVICES");

            if (services.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No services available.[/]");
            }
            else
            {
                var table = new Spectre.Console.Table();
                table.Expand();
                table.Border(TableBorder.Rounded);
                table.AddColumn(new TableColumn("[yellow]Service Name[/]").Centered());
                table.AddColumn(new TableColumn("[green]Fee (₱)[/]").Centered());

                foreach (var s in services)
                {
                    table.AddRow(s.ServiceName, $"₱{s.Fee:F2}");
                }

                AnsiConsole.Write(table);
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

       public void Checkout()
        {
            Console.Clear();
            DrawHeader("CHECKOUT");

            var cart = new List<(string Item, int Quantity, decimal Price, string Type, Product ProductRef)>();
            bool done = false;
            while (!done)
            {
                Console.Clear();
                DrawHeader("CHECKOUT-CART");
                DisplayCart(cart);

                Console.WriteLine("(1) Add Product");
                Console.WriteLine("(2) Add Service");
                Console.WriteLine("(3) Edit Quantity");
                Console.WriteLine("(4) Delete Item from Cart");
                Console.WriteLine("(5) Checkout Now");
                Console.WriteLine("(6) Cancel & Return");
                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddProductToCart(cart);
                        break;
                    case "2":
                        AddServiceToCart(cart);
                        break;
                    case "3":
                        EditCartQuantity(cart);
                        break;
                    case "4":
                        RemoveCartItem(cart);
                        break;
                    case "5":
                        if (cart.Count == 0)
                        {
                            AnsiConsole.MarkupLine("[red]Cart is empty! Add items before checkout.[/]");
                            Console.ReadKey();
                        }
                        else
                        {
                            FinalizeCheckout(cart);
                            done = true;
                        }
                        break;
                    case "6":
                        done = true;
                        break;
                    default:
                        AnsiConsole.MarkupLine("[red]Invalid choice! Try again.[/]");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void DisplayCart(List<(string Item, int Quantity, decimal Price, string Type, Product ProductRef)> cart)
        {
            var table = new Spectre.Console.Table();
            table.Expand();
            table.AddColumn(new TableColumn("[yellow]Index[/]").Centered());
            table.AddColumn(new TableColumn("[yellow]Item[/]").Centered());
            table.AddColumn(new TableColumn("[green]Type[/]").Centered());
            table.AddColumn(new TableColumn("[cyan]Qty[/]").Centered());
            table.AddColumn(new TableColumn("[magenta]Unit Price[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Subtotal[/]").Centered());

            decimal subtotal = 0m;
            for (int i = 0; i < cart.Count; i++)
            {
                var c = cart[i];
                decimal line = c.Price * c.Quantity;
                subtotal += line;
                table.AddRow((i + 1).ToString(), c.Item, c.Type, c.Quantity.ToString(), $"₱{c.Price:F2}", $"₱{line:F2}");
            }
            decimal vatRate = 0.12m;
            decimal vat = subtotal * vatRate;
            decimal total = subtotal + vat;

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine($"[bold yellow]Subtotal:[/] ₱{subtotal:F2}");
            AnsiConsole.MarkupLine($"[bold cyan]VAT (12%):[/] ₱{vat:F2}");
            AnsiConsole.MarkupLine($"[bold green]TOTAL AMOUNT TO PAY:[/] ₱{total:F2}");
            Console.WriteLine(" ");
        }
        private void AddProductToCart(List<(string Name, int Qty, decimal Price, string Type, Product ProductRef)> cart)
        {
            Console.Clear();
            DrawHeader("ADD PRODUCT TO CART");
            if (inventory.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No products available.[/]");
                Console.ReadKey();
                return;
            }

            var table = new Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn("Index");
            table.AddColumn("Product");
            table.AddColumn("Stock");
            table.AddColumn("Price");

            for (int i = 0; i < inventory.Count; i++)
            {
                string expiryText = (inventory[i].ExpiryDate == DateTime.MaxValue) ? "N/A" : inventory[i].ExpiryDate.ToString("dd/MM/yyyy");
                table.AddRow((i + 1).ToString(), inventory[i].ProductName, inventory[i].Stock.ToString(), $"₱{inventory[i].Price:F2}");
            }
            AnsiConsole.Write(table);
            Console.Write("\nSelect product number: ");
            if (!int.TryParse(Console.ReadLine(), out int prodIndex) || prodIndex < 1 || prodIndex > inventory.Count)
            {
                Console.WriteLine("Invalid selection.");
                Console.ReadKey();
                return;
            }

            var selectedProduct = inventory[prodIndex - 1];
            Console.Write($"Enter quantity (Available: {selectedProduct.Stock}): ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Invalid qty.");
                Console.ReadKey();
                return;
            }
            if (qty > selectedProduct.Stock)
            {
                AnsiConsole.MarkupLine("[red]Quantity exceeds available stock.[/]");
                Console.ReadKey();
                return;
            }

            // If item already in cart, increment qty (no separate 'add to cart' step)
            var existing = cart.FindIndex(c => c.Name == selectedProduct.ProductName && c.Type == "Product");
            if (existing >= 0)
            {
                var cur = cart[existing];
                if (cur.Qty + qty > selectedProduct.Stock)
                {
                    AnsiConsole.MarkupLine("[red]Total quantity in cart exceeds stock.[/]");
                    Console.ReadKey();
                    return;
                }
                cart[existing] = (cur.Name, cur.Qty + qty, cur.Price, cur.Type, cur.ProductRef);
            }
            else
            {
                cart.Add((selectedProduct.ProductName, qty, selectedProduct.Price, "Product", selectedProduct));
            }
        }

        private void AddServiceToCart(List<(string Name, int Qty, decimal Price, string Type, Product ProductRef)> cart)
        {
            Console.Clear();
            DrawHeader("ADD SERVICE TO CART");
            if (services.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No services available.[/]");
                Console.ReadKey();
                return;
            }

            var table = new Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn("Index");
            table.AddColumn("Service");
            table.AddColumn("Fee");

            for (int i = 0; i < services.Count; i++)
            {
                table.AddRow((i + 1).ToString(), services[i].ServiceName, $"₱{services[i].Fee:F2}");
            }
            AnsiConsole.Write(table);
            Console.Write("\nSelect service number: ");
            if (!int.TryParse(Console.ReadLine(), out int svcIndex) || svcIndex < 1 || svcIndex > services.Count)
            {
                Console.WriteLine("Invalid selection.");
                Console.ReadKey();
                return;
            }

            var selectedService = services[svcIndex - 1];
            // Services are typically qty=1 but allow multiple if needed
            Console.Write($"Enter quantity (usually 1): ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Invalid qty.");
                Console.ReadKey();
                return;
            }

            var existing = cart.FindIndex(c => c.Name == selectedService.ServiceName && c.Type == "Service");
            if (existing >= 0)
            {
                var cur = cart[existing];
                cart[existing] = (cur.Name, cur.Qty + qty, cur.Price, cur.Type, cur.ProductRef);
            }
            else
            {
                cart.Add((selectedService.ServiceName, qty, selectedService.Fee, "Service", null));
            }
        }

        private void EditCartQuantity(List<(string Name, int Qty, decimal Price, string Type, Product ProductRef)> cart)
        {
            Console.Write("\nEnter item index to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > cart.Count)
            {
                Console.WriteLine("Invalid index.");
                Console.ReadKey();
                return;
            }
            var item = cart[idx - 1];
            Console.Write($"Enter new quantity for {item.Name}: ");
            if (!int.TryParse(Console.ReadLine(), out int newQty) || newQty <= 0)
            {
                Console.WriteLine("Invalid qty.");
                Console.ReadKey();
                return;
            }
            // If product, check stock
            if (item.Type == "Product" && item.ProductRef != null && newQty > item.ProductRef.Stock)
            {
                AnsiConsole.MarkupLine("[red]Quantity exceeds available stock.[/]");
                Console.ReadKey();
                return;
            }
            cart[idx - 1] = (item.Name, newQty, item.Price, item.Type, item.ProductRef);
        }

        private void RemoveCartItem(List<(string Name, int Qty, decimal Price, string Type, Product ProductRef)> cart)
        {
            Console.Write("\nEnter item index to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > cart.Count)
            {
                Console.WriteLine("Invalid index.");
                Console.ReadKey();
                return;
            }
            cart.RemoveAt(idx - 1);
        }

        private void FinalizeCheckout(List<(string Name, int Qty, decimal Price, string Type, Product ProductRef)> cart)
        {
            DrawHeader("FINALIZE PAYMENT");

            var itemsForReceipt = new List<(string Name, int Qty, decimal Price, string Type)>();
            decimal subtotal = 0m;

            foreach (var c in cart)
            {
                itemsForReceipt.Add((c.Name, c.Qty, c.Price, c.Type));
                subtotal += c.Price * c.Qty;
            }

            decimal vat = Math.Round(subtotal * DefaultVAT, 2);
            decimal total = subtotal + vat;

            // FIX: This makes receiptItems available in this scope
            var receiptItems = itemsForReceipt;

            // Ask for payment
            Console.Write("\nEnter amount paid: ₱");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amountPaid))
            {
                Console.WriteLine("Invalid amount!");
                Console.ReadKey();
                return;
            }
            if (amountPaid < total)
            {
                Console.WriteLine("Insufficient payment!");
                Console.ReadKey();
                return;
            }

            decimal change = amountPaid - total;
            Console.WriteLine($"\nChange: ₱{change:F2}");
            SpectreReceipt.PrintReceipt(
            "VET CLINIC RECEIPT",
                receiptItems,
                subtotal,
                vat,
                total,
                amountPaid,
                change
               );

            // Save a txt copy + open Notepad
            var path = FileHandler.SaveReceipt("Walk-in Customer", receiptItems, DefaultVAT);
        }

        public void UseProduct()
        {
            // Keep this for legacy staff.UpdateStockNum() calls if used
            Console.Clear();
            DrawHeader("USE PRODUCT");
            var inventoryList = GetInventory();
            if (inventoryList == null || inventoryList.Count == 0)
            {
                Console.WriteLine("No products available.");
                Console.ReadKey();
                return;
            }

            var table = new Spectre.Console.Table();
            table.Expand();
            table.Border(TableBorder.Rounded);
            table.AddColumn(new TableColumn("[yellow]Index[/]").Centered());
            table.AddColumn(new TableColumn("[green]Product Name[/]").Centered());
            table.AddColumn(new TableColumn("[cyan]Stock[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Price (₱)[/]").Centered());

            for (int i = 0; i < inventoryList.Count; i++)
            {
                table.AddRow(
                    (i + 1).ToString(),
                    inventoryList[i].ProductName,
                    inventoryList[i].Stock.ToString(),
                    $"₱{inventoryList[i].Price:F2}"
                );
            }
            AnsiConsole.Write(table);

            Console.Write("\nSelect product number: ");
            if (!int.TryParse(Console.ReadLine(), out int prodIndex) || prodIndex < 1 || prodIndex > inventoryList.Count)
            {
                Console.WriteLine("Invalid selection.");
                Console.ReadKey();
                return;
            }

            var selectedProduct = inventoryList[prodIndex - 1];

            int qty = 0;
            bool isValidQty = false;
            do
            {
                Console.Write($"Enter quantity to use (Available: {selectedProduct.Stock}): ");
                var input = Console.ReadLine();
                if (!int.TryParse(input, out qty))
                {
                    AnsiConsole.MarkupLine(" [red]Invalid number. Try again.[/]");
                    continue;
                }
                if (qty > selectedProduct.Stock)
                {
                    AnsiConsole.MarkupLine(" [red] Quantity exceeds available stock.[/]");
                }
                else if (qty <= 0)
                {
                    AnsiConsole.MarkupLine(" [red] Quantity must be a positive whole number.[/]");
                }
                else
                {
                    isValidQty = true;
                }
            } while (!isValidQty);

            decimal total = qty * selectedProduct.Price;
            Console.WriteLine($"\nTotal: ₱{total:F2}");

            Console.Write("Enter amount paid: ₱");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amountPaid))
            {
                AnsiConsole.MarkupLine("[red]Invalid amount![/]");
                Console.ReadKey();
                Thread.Sleep(3000);
                return;
            }

            if (amountPaid < total)
            {
                Console.WriteLine("[red]Insufficient payment![/]");
                Console.ReadKey();
                return;
            }

            decimal change = amountPaid - total;
            Console.WriteLine($"\nChange: ₱{change:F2}");

            selectedProduct.Stock -= qty;
            FileHandler.SaveProducts(inventory);

           
            var list = new List<(string Name, int Qty, decimal Price, string Type)> { (selectedProduct.ProductName, qty, selectedProduct.Price, "Product") };
            string receiptPath = FileHandler.SaveReceipt("Walk-in Customer", list, DefaultVAT);
            Console.WriteLine($"\nReceipt saved: {receiptPath}");

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        public void ViewSalesReports()
        {
            DrawHeader("SALES REPORT MENU");

            Console.WriteLine("[1] Daily Report (today)");
            Console.WriteLine("[2] Weekly Report (last 7 days)");
            Console.WriteLine("[3] Monthly Report (current month)");
            Console.WriteLine("[4] Yearly Report (current year)");
            Console.WriteLine("[5] View by Specific Date (YYYY-MM-DD)");
            Console.WriteLine("[6] View by Specific Month (MM-YYYY)");
            Console.WriteLine("[7] View by Specific Year (YYYY)");
            Console.WriteLine("[8] Return");
            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            DateTime today = DateTime.Now;

            IEnumerable<SaleRecord> reportData = sales;

            switch (choice)
            {
                case 1:
                    reportData = sales.Where(s => s.Date.Date == today.Date);
                    break;
                case 2:
                    reportData = sales.Where(s => (today - s.Date).TotalDays <= 7);
                    break;
                case 3:
                    reportData = sales.Where(s => s.Date.Month == today.Month && s.Date.Year == today.Year);
                    break;
                case 4:
                    reportData = sales.Where(s => s.Date.Year == today.Year);
                    break;
                case 5:
                    Console.Write("Enter date (YYYY-MM-DD): ");
                    if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                    {
                        reportData = sales.Where(s => s.Date.Date == d.Date);
                    }
                    else
                    {
                        Console.WriteLine("Invalid date format.");
                        return;
                    }
                    break;
                case 6:
                    Console.Write("Enter month and year (MM-YYYY): ");
                    string[] parts = Console.ReadLine().Split('-');
                    if (parts.Length == 2 &&
                        int.TryParse(parts[0], out int month) &&
                        int.TryParse(parts[1], out int year))
                    {
                        reportData = sales.Where(s => s.Date.Month == month && s.Date.Year == year);
                    }
                    else
                    {
                        Console.WriteLine("Invalid format.");
                        return;
                    }
                    break;
                case 7:
                    Console.Write("Enter year (YYYY): ");
                    if (int.TryParse(Console.ReadLine(), out int yr))
                    {
                        reportData = sales.Where(s => s.Date.Year == yr);
                    }
                    else
                    {
                        Console.WriteLine("Invalid year.");
                        return;
                    }
                    break;
                case 8:
                    return;
                default:
                    Console.WriteLine("Invalid selection.");
                    return;
            }

            Console.Clear();
            var table = new Spectre.Console.Table();
            table.Expand();
            table.AddColumn("Date");
            table.AddColumn("Item");
            table.AddColumn("Qty");
            table.AddColumn("Total (₱)");

            decimal totalSales = 0;
            foreach (var record in reportData)
            {
                table.AddRow(record.Date.ToString("yyyy-MM-dd HH:mm"), record.Item, record.Quantity.ToString(), $"₱{record.TotalAmount:F2}");
                totalSales += record.TotalAmount;
            }

            table.AddEmptyRow();
            table.AddRow("", "", "[bold yellow]Total Sales:[/]", $"₱{totalSales:F2}");

            AnsiConsole.Write(table);
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            VeterinarySystem system = new VeterinarySystem();
            system.Start();
        }
    }
}