using EFCoreAssignment04.Contexts;
using EntityFramework04.Services;

namespace EntityFramework04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BankDbContext context = new BankDbContext();

            BankService bankService = new BankService(context);

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("       National Bank - Management");
                Console.WriteLine("======================================");

                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");

                Console.WriteLine("--------------------------------------");

                Console.Write("Enter choice: ");

                string input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine(
                        "\nInvalid input. Please enter a number.");

                    Console.WriteLine(
                        "Press any key to return to the menu...");

                    Console.ReadKey(true);

                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:

                            bankService.AddCustomer();

                            break;

                        case 2:

                            bankService.OpenAccount();

                            break;

                        case 3:

                            bankService.UpdateAccountStatus();

                            break;

                        case 4:

                            bankService.RemoveAccountFromCustomer();

                            break;

                        case 5:

                            bankService.ListAllCustomers();

                            break;

                        case 0:

                            isRunning = false;

                            Console.WriteLine(
                                "\nThank you for using National Bank Management System.");

                            break;

                        default:

                            Console.WriteLine(
                                "\nInvalid choice. Please select from 0 to 5.");

                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "\nAn error occurred while performing the operation.");

                    Console.WriteLine(ex.Message);
                }

                if (isRunning)
                {
                    Console.WriteLine(
                        "\nPress any key to return to the menu...");

                    Console.ReadKey(true);
                }
            }
        }
    }
}
