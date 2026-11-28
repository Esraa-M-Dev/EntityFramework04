using EFCoreAssignment04.Contexts;
using EFCoreAssignment04.Enums;
using EFCoreAssignment04.Models;
using EntityFramework04.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework04.Services
{
    public class BankService
    {
        private readonly BankDbContext _context;

        public BankService(BankDbContext context)
        {
            _context = context;
        }

        // =========================================
        // 1. Add New Customer
        // =========================================

        public void AddCustomer()
        {
            Console.WriteLine("\n--- Add New Customer ---");

            string fullName = InputHelper.ReadRequired("Full Name: ");

            string nationalId;

            while (true)
            {
                nationalId = InputHelper.ReadRequired("National ID: ");

                if (nationalId.Length == 14
                    && nationalId.All(char.IsDigit))
                {
                    bool exists = _context.Customers
                        .Any(c => c.NationalId == nationalId);

                    if (!exists)
                        break;

                    Console.WriteLine("National ID already exists.");
                }
                else
                {
                    Console.WriteLine(
                        "National ID must contain exactly 14 digits.");
                }
            }

            DateTime dateOfBirth =
                InputHelper.ReadDate("Date of Birth (yyyy-MM-dd): ");

            string email;

            while (true)
            {
                email = InputHelper.ReadRequired("Email: ");

                try
                {
                    var mailAddress = new MailAddress(email);

                    if (mailAddress.Address == email)
                        break;
                }
                catch
                {
                }

                Console.WriteLine("Invalid email. Try again.");
            }

            string phone;

            while (true)
            {
                phone = InputHelper.ReadRequired("Phone: ");

                if (phone.Length == 11 && phone.All(char.IsDigit))
                    break;

                Console.WriteLine("Phone must contain 11 digits.");
            }

            string address =
                InputHelper.ReadRequired("Address: ");

            CustomerType customerType =
                InputHelper.ReadEnum<CustomerType>("Customer Type:");

            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            _context.Customers.Add(customer);

            _context.SaveChanges();

            Console.WriteLine(
                $"\nCustomer created successfully. CustomerId = {customer.Id}");
        }


        // =========================================
        // 2. Open New Account
        // =========================================

        public void OpenAccount()
        {
            Console.WriteLine("\n--- Open New Account ---");

            string accountNumber =
                InputHelper.ReadRequired("Account Number: ");

            bool accountExists = _context.Accounts
                .Any(a => a.AccountNumber == accountNumber);

            if (accountExists)
            {
                Console.WriteLine("Account number already exists.");
                return;
            }

            AccountType accountType =
                InputHelper.ReadEnum<AccountType>("Account Type:");

            string branchCode =
                InputHelper.ReadRequired("Branch Code: ");

            int customerId =
                InputHelper.ReadInt("Customer Id: ");

            OwnershipType ownershipType =
                InputHelper.ReadEnum<OwnershipType>("Ownership Role:");

            Console.WriteLine(
                $"\nValidating branch '{branchCode}' and customer {customerId}...");

            Branch branch = _context.Branches
                .FirstOrDefault(b => b.Code == branchCode);

            if (branch == null)
            {
                Console.WriteLine("Branch does not exist.");
                return;
            }

            Customer customer = _context.Customers
                .FirstOrDefault(c => c.Id == customerId);

            if (customer == null)
            {
                Console.WriteLine("Customer does not exist.");
                return;
            }

            Account account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                CurrentBalance = 0,
                OpeningDate = DateTime.Now,
                BranchCode = branchCode
            };

            CustomerAccount customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            _context.Accounts.Add(account);

            _context.CustomerAccounts.Add(customerAccount);

            _context.SaveChanges();

            Console.WriteLine(
                $"\nAccount '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
        }


        // =========================================
        // 3. Update Account Status
        // =========================================

        public void UpdateAccountStatus()
        {
            Console.WriteLine("\n--- Update Account Status ---");

            string accountNumber =
                InputHelper.ReadRequired("Account Number: ");

            int customerId =
                InputHelper.ReadInt("Customer Id: ");

            CustomerAccount customerAccount =
                _context.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber
                    && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine(
                    "Account ownership link not found.");
                return;
            }

            AccountStatus newStatus =
                InputHelper.ReadEnum<AccountStatus>("New Status:");

            customerAccount.AccountStatus = newStatus;

            _context.SaveChanges();

            Console.WriteLine(
                $"Status updated to {newStatus}.");
        }


        // =========================================
        // 4. Remove Account From Customer
        // =========================================

        public void RemoveAccountFromCustomer()
        {
            Console.WriteLine("\n--- Remove Account From Customer ---");

            string accountNumber =
                InputHelper.ReadRequired("Account Number: ");

            int customerId =
                InputHelper.ReadInt("Customer Id: ");

            CustomerAccount customerAccount =
                _context.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber
                    && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine(
                    "Customer account link not found.");
                return;
            }

            _context.CustomerAccounts.Remove(customerAccount);

            _context.SaveChanges();

            Console.WriteLine("\nOwnership link deleted.");

            bool hasOtherOwners = _context.CustomerAccounts
                .Any(ca => ca.AccountNumber == accountNumber);

            if (!hasOtherOwners)
            {
                Account account = _context.Accounts
                    .FirstOrDefault(a =>
                        a.AccountNumber == accountNumber);

                if (account != null)
                {
                    _context.Accounts.Remove(account);

                    _context.SaveChanges();

                    Console.WriteLine(
                        $"That was the last owner - account '{accountNumber}' was also removed.");
                }
            }
        }


        // =========================================
        // 5. List All Customers With Accounts
        // =========================================

        public void ListAllCustomers()
        {
            Console.WriteLine("\n--- All Customers ---\n");

            var customers = _context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            if (!customers.Any())
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (Customer customer in customers)
            {
                Console.WriteLine(
                    $"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (!customer.CustomerAccounts.Any())
                {
                    Console.WriteLine("    (no accounts)");
                    Console.WriteLine();
                    continue;
                }

                foreach (CustomerAccount customerAccount
                    in customer.CustomerAccounts)
                {
                    Account account = customerAccount.Account;

                    Console.WriteLine(
                        $"    {account.AccountNumber}  " +
                        $"{account.AccountType}  " +
                        $"Balance: {account.CurrentBalance:N2}  " +
                        $"{customerAccount.OwnershipType}  " +
                        $"{customerAccount.AccountStatus}  " +
                        $"@ {account.Branch.Name}");
                }

                Console.WriteLine();
            }
        }
    }
}
