using System;
using System.Linq;
using ContactManager.Services;
using ContactManager.Helpers;

namespace ContactManager
{
    class Program
    {
        static void Main(string[] args)
        {
            // Setup
            var fileService = new FileService();
            var contactService = new ContactService(fileService);

            Console.WriteLine("=== CONTACT MANAGER ===");
            Console.WriteLine("Loading data...");
            
            var contacts = contactService.GetAllContacts();
            
            if (contacts.Any())
            {
                Console.WriteLine($"Loaded {contacts.Count} contact(s) from storage.");
                Console.WriteLine("\nRecent contacts:");

                var recentContacts = contacts.OrderByDescending(c => c.CreationDate).Take(5);
                foreach (var contact in recentContacts)
                {
                    Console.WriteLine($" • {contact.Name} - {contact.Email} (ID: {contact.Id})");
                }
            }
            else
            {
                Console.WriteLine("No existing contacts found. Starting fresh!");
            }
            
            Console.WriteLine("\nPress any key to continue to main menu...");
            Console.ReadKey();
            
            bool running = true;

            // Main program loop
            while (running)
            {
                MenuHelper.DisplayMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddContact(contactService);
                        break;
                    case "2":
                        EditContact(contactService);
                        break;
                    case "3":
                        DeleteContact(contactService);
                        break;
                    case "4":
                        ViewContact(contactService);
                        break;
                    case "5":
                        ListAllContacts(contactService);
                        break;
                    case "6":
                        SearchContacts(contactService);
                        break;
                    case "7":
                        FilterContacts(contactService);
                        break;
                    case "8":
                        SaveContacts(contactService);
                        break;
                    case "9":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        MenuHelper.WaitForKey();
                        break;
                }
            }
        }

        static void AddContact(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== ADD CONTACT ===\n");

            Console.Write("Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Phone: ");
            string phone = Console.ReadLine() ?? "";

            try
            {
                var contact = service.AddContact(name, email, phone);
                Console.WriteLine($"\nContact added with ID: {contact.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            MenuHelper.WaitForKey();
        }

        static void EditContact(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== EDIT CONTACT ===\n");

            Console.Write("Enter Contact ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
                MenuHelper.WaitForKey();
                return;
            }

            var contact = service.GetContactById(id);
            if (contact == null)
            {
                Console.WriteLine("Contact not found");
                MenuHelper.WaitForKey();
                return;
            }

            Console.WriteLine($"\nEditing: {contact.Name}");
            Console.WriteLine("(Press Enter to keep current value)\n");

            Console.Write($"New Name [{contact.Name}]: ");
            string name = Console.ReadLine() ?? "";

            Console.Write($"New Email [{contact.Email}]: ");
            string email = Console.ReadLine() ?? "";

            Console.Write($"New Phone [{contact.Phone}]: ");
            string phone = Console.ReadLine() ?? "";

            if (service.EditContact(id, name, email, phone))
            {
                Console.WriteLine("\nContact updated!");
            }
            else
            {
                Console.WriteLine("\nFailed to update contact");
            }

            MenuHelper.WaitForKey();
        }

        static void DeleteContact(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== DELETE CONTACT ===\n");

            Console.Write("Enter Contact ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
                MenuHelper.WaitForKey();
                return;
            }

            var contact = service.GetContactById(id);
            if (contact == null)
            {
                Console.WriteLine("Contact not found");
                MenuHelper.WaitForKey();
                return;
            }

            Console.WriteLine($"\nDelete {contact.Name}? (y/n): ");
            string confirm = Console.ReadLine()?.ToLower() ?? "";

            if (confirm == "y" || confirm == "yes")
            {
                if (service.DeleteContact(id))
                {
                    Console.WriteLine("Contact deleted");
                }
                else
                {
                    Console.WriteLine("Delete failed");
                }
            }
            else
            {
                Console.WriteLine("Delete cancelled");
            }

            MenuHelper.WaitForKey();
        }

        static void ViewContact(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== VIEW CONTACT ===\n");

            Console.Write("Enter Contact ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
                MenuHelper.WaitForKey();
                return;
            }

            var contact = service.GetContactById(id);
            if (contact != null)
            {
                MenuHelper.DisplayContact(contact);
            }
            else
            {
                Console.WriteLine("Contact not found");
            }

            MenuHelper.WaitForKey();
        }

        static void ListAllContacts(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== ALL CONTACTS ===\n");

            var contacts = service.GetAllContacts();
            MenuHelper.DisplayContacts(contacts);

            MenuHelper.WaitForKey();
        }

        static void SearchContacts(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== SEARCH CONTACTS ===\n");

            Console.Write("Enter search term: ");
            string term = Console.ReadLine() ?? "";

            var results = service.SearchContacts(term);
            Console.WriteLine($"\nFound {results.Count} result(s):");
            MenuHelper.DisplayContacts(results);

            MenuHelper.WaitForKey();
        }

        static void FilterContacts(ContactService service)
        {
            Console.Clear();
            Console.WriteLine("=== FILTER CONTACTS ===\n");
            Console.WriteLine("1. By name (starts with)");
            Console.WriteLine("2. By email domain");
            Console.Write("Choose (1-2): ");
            
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Enter name start: ");
                    string prefix = Console.ReadLine() ?? "";
                    var nameResults = service.FilterContacts(c => 
                        c.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
                    MenuHelper.DisplayContacts(nameResults);
                    break;
                
                case "2":
                    Console.Write("Enter domain (e.g., gmail.com): ");
                    string domain = Console.ReadLine() ?? "";
                    var emailResults = service.FilterContacts(c => 
                        c.Email.EndsWith("@" + domain, StringComparison.OrdinalIgnoreCase));
                    MenuHelper.DisplayContacts(emailResults);
                    break;
                
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }

            MenuHelper.WaitForKey();
        }

        static void SaveContacts(ContactService service)
        {
            service.SaveChanges();
            Console.WriteLine("\nContacts saved!");
            MenuHelper.WaitForKey();
        }
    }
}