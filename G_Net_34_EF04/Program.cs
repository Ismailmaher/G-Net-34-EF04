using G_Net_34_EF04.models;
using Microsoft.EntityFrameworkCore;
namespace G_Net_34_EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new BankManagementSystem();
            
           

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("      National Bank - Management");
                Console.WriteLine("==================================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddCustomer(db); break;
                        case "2": OpenAccount(db); break;
                        case "3": UpdateAccountStatus(db); break;
                        case "4": RemoveAccount(db); break;
                        case "5": ListCustomers(db); break;
                        case "0": return; // Exit
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                }

                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }

        static void AddCustomer(BankManagementSystem db)
        {
            Console.WriteLine("--- Add New Customer ---");
            Console.Write("Full Name       : "); string name = Console.ReadLine();
            Console.Write("National ID     : "); string natId = Console.ReadLine();
            Console.Write("Date of Birth   : (yyyy-MM-dd) ");
            DateTime.TryParse(Console.ReadLine(), out DateTime dob);
            Console.Write("Email           : "); string email = Console.ReadLine();
            Console.Write("Phone           : "); string phone = Console.ReadLine();
            Console.Write("Address         : "); string address = Console.ReadLine();

            Console.WriteLine("Customer Type:");
            Console.WriteLine("  1) Individual");
            Console.WriteLine("  2) Business");
            Console.Write("Choice: ");
            string typeChoice = Console.ReadLine();
            string type = typeChoice == "2" ? "Business" : "Individual";

            var customer = new Customer
            {
                FullName = name,
                NationalId = natId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = type
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.Id}");
            Console.ResetColor();
        }

        static void OpenAccount(BankManagementSystem db)
        {
            Console.WriteLine("--- Open New Account ---");
            Console.Write("Account Number : "); string accNumber = Console.ReadLine();

            Console.WriteLine("Account Type:");
            Console.WriteLine("  1) Savings");
            Console.WriteLine("  2) Current");
            Console.WriteLine("  3) Business");
            Console.Write("Choice: ");
            string accTypeChoice = Console.ReadLine();
            string accType = accTypeChoice == "2" ? "Current" : (accTypeChoice == "3" ? "Business" : "Savings");

            Console.Write("Branch Code    : "); string branchCode = Console.ReadLine();
            Console.Write("Customer Id    : ");
            int.TryParse(Console.ReadLine(), out int custId);

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("  1) Primary");
            Console.WriteLine("  2) CoHolder");
            Console.Write("Choice: ");
            string roleChoice = Console.ReadLine();
            string role = roleChoice == "2" ? "CoHolder" : "Primary";

            
            Console.WriteLine($"\nValidating branch '{branchCode}' and customer #{custId}...");
            Console.ResetColor();

            var branch = db.Branches.Find(branchCode);
            var customer = db.Customers.Find(custId);

            if (branch == null || customer == null)
            {
                Console.WriteLine("Validation failed: Branch or Customer does not exist!");
                return;
            }

            
            var account = db.Accounts.Find(accNumber);
            if (account == null)
            {
                account = new Account
                {
                    AccountNumber = accNumber,
                    AccountType = accType,
                    BranchCode = branchCode,
                    OpeningDate = DateTime.Now,
                    CurrentBalance = 0
                };
                db.Accounts.Add(account);
            }

       
            var link = new CustomerAccount
            {
                CustomerId = custId,
                AccountNumber = accNumber,
                OwnershipStartDate = DateTime.Now,
                OwnershipRole = role,
                AccountStatus = "Active"
            };
            db.CustomerAccounts.Add(link);
            db.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Account '{accNumber}' created and linked to customer {custId} as {role} owner.");
            Console.ResetColor();
        }

        static void UpdateAccountStatus(BankManagementSystem db)
        {
            Console.WriteLine("--- Update Account Status ---");
            Console.Write("Account Number : "); string accNumber = Console.ReadLine();
            Console.Write("Customer Id    : ");
            int.TryParse(Console.ReadLine(), out int custId);

            Console.WriteLine("New Status:");
            Console.WriteLine("  1) Active");
            Console.WriteLine("  2) Closed");
            Console.Write("Choice: ");
            string statusChoice = Console.ReadLine();
            string newStatus = statusChoice == "2" ? "Closed" : "Active";

            var link = db.CustomerAccounts.FirstOrDefault(c => c.AccountNumber == accNumber && c.CustomerId == custId);

            if (link != null)
            {
                link.AccountStatus = newStatus;
                db.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nStatus updated to {newStatus}.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Record not found!");
            }
        }

        static void RemoveAccount(BankManagementSystem db)
        {
            Console.WriteLine("--- Remove Account From Customer ---");
            Console.Write("Account Number : "); string accNumber = Console.ReadLine();
            Console.Write("Customer Id    : ");
            int.TryParse(Console.ReadLine(), out int custId);

            var link = db.CustomerAccounts.FirstOrDefault(c => c.AccountNumber == accNumber && c.CustomerId == custId);

            if (link != null)
            {
                db.CustomerAccounts.Remove(link);
                db.SaveChanges(); 

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nOwnership link deleted.");

              
                bool hasOtherOwners = db.CustomerAccounts.Any(c => c.AccountNumber == accNumber);
                if (!hasOtherOwners)
                {
                    var account = db.Accounts.Find(accNumber);
                    if (account != null)
                    {
                        db.Accounts.Remove(account);
                        db.SaveChanges();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"That was the last owner - account '{accNumber}' was also removed.");
                    }
                }
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Ownership link not found!");
            }
        }

        static void ListCustomers(BankManagementSystem db)
        {
            Console.WriteLine("--- All Customers ---");

            
            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"\n#{c.Id} {c.FullName} ({c.CustomerType})");

                if (!c.CustomerAccounts.Any())
                {
                    Console.WriteLine("    (no accounts)");
                }
                else
                {
                    foreach (var ca in c.CustomerAccounts)
                    {
                        string bName = ca.Account.Branch != null ? ca.Account.Branch.Name : "Unknown Branch";
                        Console.WriteLine($"    {ca.AccountNumber,-10} {ca.Account.AccountType,-10} Balance: {ca.Account.CurrentBalance,10:N2}   {ca.OwnershipRole,-8} {ca.AccountStatus,-8} @ {bName}");
                    }
                }
            }
        }
    }
}
