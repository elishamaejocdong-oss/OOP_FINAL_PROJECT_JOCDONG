using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class Staff : User, IStaff
    {
        private VeterinarySystem system;
        public Staff(string user, string pass, VeterinarySystem system)
        {
            username = user;
            password = pass;
            this.system = system;
        }
        public bool ValidatePassword(string input)
        {
            return password == input;
        }
        public override void ShowUser()
        {
            Console.WriteLine($"Logged in as STAFF:{username}");
        }

        public void ManagePatients()
        {
            int choice = 0;
            do
            {
                system.DrawHeader("PATIENT MANAGEMENT");
                Console.WriteLine("[1] Register Owner");
                Console.WriteLine("[2] View All Patient");
                Console.WriteLine("[3] Edit Patient Information");
                Console.WriteLine("[4] Return to Staff Menu");
                Console.Write("Enter choice: ");

                try
                {
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input)) continue;
                    choice = int.Parse(input);
                    switch (choice)
                    {
                        case 1:
                            system.AddOwnerandAnimal();
                            break;
                        case 2:
                            system.DisplayAllInformation();
                            break;
                        case 3:
                            system.EditPatientInfo();
                            break;
                        case 4:
                            Console.WriteLine("Returning to Staff Menu...");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number!");
                }
            } while (choice != 4);
        }

        public void UpdateStockNum()
        {
            system.UseProduct();
        }

        public void SearchProductMenu()
        {
            SearchMenu.SearchProductMenu(system);
        }

        public void SearchServiceMenu()
        {
            SearchMenu.SearchServiceMenu(system);
        }

    }

    public class Admin : User, IAdmin
    {
        private VeterinarySystem system;
        private List<Service> services;
        public Admin(string user, string pass, VeterinarySystem system)
        {
            username = user;
            password = pass;
            this.system = system;

            services = new List<Service>();
        }
        public bool ValidatePassword(string input)
        {
            return password == input;
        }
        public override void ShowUser()
        {
            Console.WriteLine($"Logged in as ADMIN: {username}");
        }

        public void ManageProducts()
        {
            int choice = 0;
            do
            {
                system.DrawHeader("PRODUCT MANAGEMENT");
                Console.WriteLine("[1] Add Product");
                Console.WriteLine("[2] Edit Product Information");
                Console.WriteLine("[3] Display Inventory");
                Console.WriteLine("[4] Delete Product");
                Console.WriteLine("[5] Search Product");
                Console.WriteLine("[0] Return to Admin Menu");
                Console.Write("Enter choice: ");

                try
                {
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input)) continue;
                    choice = int.Parse(input);
                    switch (choice)
                    {
                        case 1:
                            system.AddProduct();
                            break;
                        case 2:
                            system.EditProductInfo();
                            break;
                        case 3:
                            system.DisplayInventory();
                            break;
                        case 4:
                            system.DeleteProduct();
                            break;
                        case 5:
                            SearchMenu.SearchProductMenu(system);
                            break;
                        case 0:
                            Console.WriteLine("Returning to Admin Menu...");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number!");
                }
            } while (choice != 0);

        }

        public void ManageServices()
        {
            int choice = 0;
            var allServices = system.GetServices();

            do
            {
                system.DrawHeader("MANAGE SERVICES");
                Console.WriteLine("[1] Add New Service");
                Console.WriteLine("[2] Edit Service Fee");
                Console.WriteLine("[3] View All Services");
                Console.WriteLine("[4] Search Service");
                Console.WriteLine("[5] Delete Service");
                Console.WriteLine("[0] Return to Admin Menu");
                Console.Write("Enter choice: ");

                try
                {
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input)) continue;
                    choice = int.Parse(input);
                    switch (choice)
                    {
                        case 1:
                            Console.Clear();
                            Console.Beep();
                            Console.Write("Enter service name: ");
                            string sName = Console.ReadLine();
                            Console.Write("Enter price (₱): ");
                            if (decimal.TryParse(Console.ReadLine(), out decimal sFee))
                            {
                                var newService = new Service(sName, sFee);
                                system.GetServices().Add(newService);
                                FileHandler.SaveServices(allServices);
                                AnsiConsole.MarkupLine("[green]Service added successfully![/]");
                                Console.ReadKey();
                            }
                            else Console.WriteLine("Invalid price!");
                            break;
                        case 2:
                            {
                                if (allServices.Count == 0)
                                {
                                    Console.WriteLine("No services available.");
                                    break;
                                }

                                system.DrawHeader("EDIT SERVICE FEE");

                                var table = new Spectre.Console.Table();
                                table.Expand();
                                table.Border(TableBorder.Rounded);
                                table.AddColumn(new TableColumn("[yellow]Index[/]").Centered());
                                table.AddColumn(new TableColumn("[green]Service Name[/]").Centered());
                                table.AddColumn(new TableColumn("[cyan]Fee (₱)[/]").Centered());

                                for (int i = 0; i < allServices.Count; i++)
                                {
                                    table.AddRow(
                                        (i + 1).ToString(),
                                        allServices[i].ServiceName,
                                        $"₱{allServices[i].Fee:F2}"
                                    );
                                }

                                AnsiConsole.Write(table);

                                Console.Write("\nSelect service to update: ");
                                if (int.TryParse(Console.ReadLine(), out int index) &&
                                    index > 0 && index <= allServices.Count)
                                {
                                    Console.Write("Enter new fee: ₱");
                                    if (decimal.TryParse(Console.ReadLine(), out decimal newFee))
                                    {
                                        allServices[index - 1].UpdateFee(newFee);
                                        FileHandler.SaveServices(allServices);
                                        AnsiConsole.MarkupLine("[green]✅ Fee updated successfully![/]");
                                        Console.ReadKey();
                                    }
                                    else
                                    {
                                        AnsiConsole.MarkupLine("[red]Invalid input![/]");
                                    }
                                }
                                else
                                {
                                    AnsiConsole.MarkupLine("[red]Invalid selection![/]");
                                }
                                break;
                            }
                        case 3:
                            system.ShowServices();
                            break;
                        case 4:
                            system.DrawHeader("SEARCH SERVICE MENU");
                            SearchMenu.SearchServiceMenu(system);
                            break;
                        case 5:
                            {
                                var serviceList = system.GetServices();
                                if (serviceList.Count == 0)
                                {
                                    Console.WriteLine("No services to delete.");
                                    break;
                                }

                                system.DrawHeader("DELETE SERVICE");

                                var table = new Spectre.Console.Table();
                                table.Expand();
                                table.Border(TableBorder.Rounded);
                                table.AddColumn(new TableColumn("[yellow]Index[/]").Centered());
                                table.AddColumn(new TableColumn("[green]Service Name[/]").Centered());
                                table.AddColumn(new TableColumn("[cyan]Fee (₱)[/]").Centered());

                                for (int i = 0; i < serviceList.Count; i++)
                                {
                                    table.AddRow(
                                        (i + 1).ToString(),
                                        serviceList[i].ServiceName,
                                        $"₱{serviceList[i].Fee:F2}"
                                    );
                                }
                                AnsiConsole.Write(table);

                                Console.Write("\nEnter service number to delete: ");
                                if (int.TryParse(Console.ReadLine(), out int index) &&
                                    index > 0 && index <= serviceList.Count)
                                {
                                    var toDelete = serviceList[index - 1];
                                    var confirm = AnsiConsole.Confirm($"Are you sure you want to delete [yellow]{toDelete.ServiceName}[/]?");

                                    if (confirm)
                                    {
                                        serviceList.Remove(toDelete);


                                        string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                                        string filePath = Path.Combine(projectRoot, "Data", "Services", $"{toDelete.ServiceName}.txt");
                                        if (File.Exists(filePath)) File.Delete(filePath);

                                        AnsiConsole.MarkupLine($"[green]{toDelete.ServiceName} deleted successfully![/]");
                                    }
                                    else
                                    {
                                        AnsiConsole.MarkupLine("[gray]Deletion cancelled.[/]");
                                    }
                                }
                                else
                                {
                                    AnsiConsole.MarkupLine("[red]Invalid selection![/]");
                                }

                                Console.WriteLine("\nPress any key to continue...");
                                Console.ReadKey();
                                break;
                            }

                        case 0:
                            Console.WriteLine("Returning to Admin Menu...");
                            break;

                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number!");
                    ManageServices();
                }
            } while (choice != 0);
        }
    }

}
