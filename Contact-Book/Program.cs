
using System;
using System.Collections.Generic;
using System.Linq;

class Contact
{
    public string Name { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
}

class Program
{
    static List<Contact> contacts = new List<Contact>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("==================================");
            Console.WriteLine("          CONTACT BOOK");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Add Contact");
            Console.WriteLine("2. View All Contacts");
            Console.WriteLine("3. Search Contact");
            Console.WriteLine("4. Delete Contact");
            Console.WriteLine("5. Exit");
            Console.WriteLine("==================================");
            Console.Write("Choose an option (1-5): ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddContact();
                    break;

                case "2":
                    ViewContacts();
                    break;

                case "3":
                    SearchContact();
                    break;

                case "4":
                    DeleteContact();
                    break;

                case "5":
                    running = false;
                    Console.WriteLine("Thank you for using Contact Book!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose 1-5.");
                    Pause();
                    break;
            }
        }
    }

    static void AddContact()
    {
        Console.Clear();
        Console.WriteLine("========== ADD CONTACT ==========");

        Console.Write("Enter full name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter last name: ");
        string lastName = Console.ReadLine() ?? "";

        Console.Write("Enter phone number: ");
        string phone = Console.ReadLine() ?? "";

        Console.Write("Enter email address: ");
        string email = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine();
            Console.WriteLine("All fields are required.");
            Pause();
            return;
        }

        Contact contact = new Contact
        {
            Name = name.Trim(),
            LastName = lastName.Trim(),
            Phone = phone.Trim(),
            Email = email.Trim()
        };

        contacts.Add(contact);

        Console.WriteLine();
        Console.WriteLine("Contact added successfully!");

        Pause();
    }

    static void ViewContacts()
    {
        Console.Clear();
        Console.WriteLine("========== ALL CONTACTS ==========");

        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts have been added yet.");
        }
        else
        {
            for (int i = 0; i < contacts.Count; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"Contact #{i + 1}");
                Console.WriteLine($"Name : {contacts[i].Name}");
                Console.WriteLine($"LastName: {contacts[i].LastName}");
                Console.WriteLine($"Phone: {contacts[i].Phone}");
                Console.WriteLine($"Email: {contacts[i].Email}");
                Console.WriteLine("----------------------------------");
            }

            Console.WriteLine($"Total contacts: {contacts.Count}");
        }

        Pause();
    }

    static void SearchContact()
    {
        Console.Clear();
        Console.WriteLine("========== SEARCH CONTACT ==========");

        Console.Write("Enter the name to search for: ");
        string searchName = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(searchName))
        {
            Console.WriteLine("Please enter a name to search for.");
            Pause();
            return;
        }

        List<Contact> results = contacts
            .Where(c => c.Name.Contains(
                searchName.Trim(),
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("No matching contacts were found.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Matching contacts:");

            foreach (Contact contact in results)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"Name : {contact.Name}");
                Console.WriteLine($"LastName: {contact.LastName}");
                Console.WriteLine($"Phone: {contact.Phone}");
                Console.WriteLine($"Email: {contact.Email}");
            }

            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Matches found: {results.Count}");
        }

        Pause();
    }

    static void DeleteContact()
    {
        Console.Clear();
        Console.WriteLine("========== DELETE CONTACT ==========");

        if (contacts.Count == 0)
        {
            Console.WriteLine("There are no contacts to delete.");
            Pause();
            return;
        }

        for (int i = 0; i < contacts.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {contacts[i].Name} - {contacts[i].Phone}");
        }

        Console.WriteLine();
        Console.Write("Enter the contact number to delete: ");

        bool validNumber = int.TryParse(
            Console.ReadLine(),
            out int contactNumber);

        if (!validNumber ||
            contactNumber < 1 ||
            contactNumber > contacts.Count)
        {
            Console.WriteLine("Invalid contact number.");
            Pause();
            return;
        }

        Contact contactToDelete = contacts[contactNumber - 1];

        Console.Write(
            $"Are you sure you want to delete {contactToDelete.Name}? (Y/N): ");

        string confirmation = Console.ReadLine() ?? "";

        if (confirmation.Equals(
            "Y",
            StringComparison.OrdinalIgnoreCase))
        {
            contacts.RemoveAt(contactNumber - 1);
            Console.WriteLine("Contact deleted successfully!");
        }
        else
        {
            Console.WriteLine("Deletion cancelled.");
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
        Console.Beep();
    }
}
