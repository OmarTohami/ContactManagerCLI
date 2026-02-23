using System;
using System.Collections.Generic;
using ContactManager.Models;

namespace ContactManager.Helpers
{
    public static class MenuHelper
    {
        public static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== CONTACT MANAGER ===");
            Console.WriteLine();
            Console.WriteLine("1. Add Contact");
            Console.WriteLine("2. Edit Contact");
            Console.WriteLine("3. Delete Contact");
            Console.WriteLine("4. View Contact");
            Console.WriteLine("5. List All Contacts");
            Console.WriteLine("6. Search Contacts");
            Console.WriteLine("7. Filter Contacts");
            Console.WriteLine("8. Save");
            Console.WriteLine("9. Exit");
            Console.WriteLine();
            Console.Write("Select an option (1-9): ");
        }

        public static void DisplayContact(Contact contact)
        {
            Console.WriteLine();
            Console.WriteLine("--- CONTACT DETAILS ---");
            Console.WriteLine($"ID: {contact.Id}");
            Console.WriteLine($"Name: {contact.Name}");
            Console.WriteLine($"Email: {contact.Email}");
            Console.WriteLine($"Phone: {contact.Phone}");
            Console.WriteLine($"Created: {contact.CreationDate.ToString()}");
            Console.WriteLine("------------------------");
        }

        public static void DisplayContacts(List<Contact> contacts)
        {
            if (contacts.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No contacts found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("CONTACTS LIST:");
            Console.WriteLine("--------------");
            
            foreach (var contact in contacts)
            {
                Console.WriteLine($"ID: {contact.Id} | Name: {contact.Name} | Email: {contact.Email} | Phone: {contact.Phone}");
            }
            Console.WriteLine("--------------");
            Console.WriteLine($"Total: {contacts.Count} contact(s)");
        }

        public static void WaitForKey()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}