using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
        public static class SearchMenu
        {
            public static void SearchProductMenu(VeterinarySystem system)
            {
                int choice = 0;
                do
                {
                    system.DrawHeader("SEARCH PRODUCT MENU");
                    Console.WriteLine("[1] Search by Product Name");
                    Console.WriteLine("[2] Search by Category");
                    Console.WriteLine("[0] Return to Previous Menu");
                    Console.Write("Enter choice: ");

                    try
                    {
                        string input = Console.ReadLine();
                        if (string.IsNullOrEmpty(input)) continue;
                        choice = int.Parse(input);

                        switch (choice)
                        {
                            case 1:
                                Console.Write("\nEnter product name: ");
                                string pname = Console.ReadLine();
                                SearchProduct.FindbyName(system.GetInventory(), pname);
                                break;

                            case 2:
                                Console.Write("\nEnter category: ");
                                string category = Console.ReadLine();
                                SearchProduct.SearchByCategory(system.GetInventory(), category);
                                break;

                            case 0:
                                Console.WriteLine("Returning to previous menu...");
                                break;

                            default:
                                Console.WriteLine("Invalid choice! Please try again.");
                                break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Please enter a valid number!");
                    }

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                } while (choice != 0);
            }

            public static void SearchServiceMenu(VeterinarySystem system)
            {
                int choice = 0;
                do
                {
                    system.DrawHeader("SEARCH SERVICE MENU");
                    Console.WriteLine("[1] Search by Service Name");
                    Console.WriteLine("[2] Search by Price Range");
                    Console.WriteLine("[0] Return to Previous Menu");
                    Console.Write("Enter choice: ");

                    try
                    {
                        string input = Console.ReadLine();
                        if (string.IsNullOrEmpty(input)) continue;
                        choice = int.Parse(input);

                        switch (choice)
                        {
                            case 1:
                                Console.Write("\nEnter service name: ");
                                string sname = Console.ReadLine();
                                SearchService.FindByName(system.GetServices(), sname);
                                break;

                            case 2:
                                Console.Write("\nEnter minimum price: ₱");
                                if (decimal.TryParse(Console.ReadLine(), out decimal min))
                                {
                                    Console.Write("Enter maximum price: ₱");
                                    if (decimal.TryParse(Console.ReadLine(), out decimal max))
                                    {
                                        SearchService.SearchByPriceRange(system.GetServices(), min, max);
                                    }
                                    else Console.WriteLine("Invalid maximum price!");
                                }
                                else Console.WriteLine("Invalid minimum price!");
                                break;

                            case 0:
                                Console.WriteLine("Returning to previous menu...");
                                break;

                            default:
                                Console.WriteLine("Invalid choice! Please try again.");
                                break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Please enter a valid number!");
                    }

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                } while (choice != 0);
            }
        }
}
