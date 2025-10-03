namespace PhoneBookApp;

public class PhoneBookService
{
    private List<PhoneBook> phoneBook = new List<PhoneBook>();

    public void SeedData()
    {
        phoneBook.Add(new PhoneBook { Name = "Yunus", Surname = "Karadağ", PhoneNumber = "05531037735" });
        phoneBook.Add(new PhoneBook { Name = "Hüseyin", Surname = "Demir", PhoneNumber = "05323021231" });
        phoneBook.Add(new PhoneBook { Name = "Damla", Surname = "Ertuğ", PhoneNumber = "05521024212" });
        phoneBook.Add(new PhoneBook { Name = "Ahmet", Surname = "Kas", PhoneNumber = "05352213021" });
        phoneBook.Add(new PhoneBook { Name = "Emre", Surname = "Zorlu", PhoneNumber = "05342123312" });
    }
    public void SaveNumber()
    {
        string name = ReadRequired("Please enter name: ");
        string surname = ReadRequired("Please enter surname: ");
        string phoneNumber = ReadRequired("Please enter phone number: ");

        if (phoneBook.Exists(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)
                               && string.Equals(x.Surname, surname, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine($"\n{name} {surname} already exists in phonebook.");
            return;
        }

        phoneBook.Add(new PhoneBook { Name = name, Surname = surname, PhoneNumber = phoneNumber });
        Console.WriteLine($"\n{name} {surname} saved successfully.");
    }
    public void DeleteNumber()
    {
        string input = ReadRequired("Please enter the name or surname of the person you want to delete: ");

        var person = phoneBook.FirstOrDefault(x =>
            string.Equals(x.Name, input, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(x.Surname, input, StringComparison.OrdinalIgnoreCase));

        if (person == null)
        {
            Console.WriteLine($"\n{input} doesn't exist in the phonebook.");
            return;
        }

        phoneBook.Remove(person);
        Console.WriteLine($"\n{person.Name} {person.Surname} has been deleted.");
    }
    public void UpdateNumber()
    {
        while (true)
        {
            string input = ReadRequired("Please enter the name or surname of the person whose number you want to update: ");

            var person = phoneBook.FirstOrDefault(x =>
                string.Equals(x.Name, input, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.Surname, input, StringComparison.OrdinalIgnoreCase));

            if (person == null)
            {
                Console.WriteLine("No match found. Please try again.");
                return;
            }

            Console.WriteLine($"\nRecord found:");
            Console.WriteLine($"Name: {person.Name}");
            Console.WriteLine($"Surname: {person.Surname}");
            Console.WriteLine($"Phone Number: {person.PhoneNumber}\n");

            string newName = ReadRequired("Please enter new name: ");
            string newSurname = ReadRequired("Please enter new surname: ");
            string newPhoneNumber = ReadRequired("Please enter new phone number: ");

            person.Name = newName;
            person.Surname = newSurname;
            person.PhoneNumber = newPhoneNumber;

            Console.WriteLine($"\nRecord updated successfully!");
            break;
        }
    }
    public void ListAllNumbers()
    {
        if (phoneBook.Count == 0)
        {
            Console.WriteLine("\nThe phone book is empty.");
            return;
        }

        Console.WriteLine("\nPhone Book");
        Console.WriteLine("**********************************************");

        foreach (var person in phoneBook)
        {
            Console.WriteLine($"Name: {person.Name} Surname: {person.Surname} Phone Number: {person.PhoneNumber}");
        }

        Console.WriteLine("\n**********************************************");
    }
    public void Search()
    {
        Console.WriteLine("Select the type you want to search");
        Console.WriteLine("**********************************************");
        Console.WriteLine("To search by first or last name: (1)");
        Console.WriteLine("To search by phone number: (2)");

        string? choice = Console.ReadLine();

        List<PhoneBook> results = new List<PhoneBook>();

        switch (choice)
        {
            case "1":
                string nameOrSurname = ReadRequired("Please enter the name or surname you want to search: ");
                results = phoneBook
                    .Where(x => x.Name.Contains(nameOrSurname, StringComparison.OrdinalIgnoreCase) ||
                                x.Surname.Contains(nameOrSurname, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                break;
            case "2":
                string phone = ReadRequired("Please enter the phone number you want to call: ");
                results = phoneBook
                    .Where(x => x.PhoneNumber.Contains(phone, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                break;
            default:
                Console.WriteLine("Invalid selection.");
                return;
        }

        if (results.Count == 0)
        {
            Console.WriteLine("\nNo records found as a result of the search.");
            return;
        }

        Console.WriteLine("\nSearch Results:");
        Console.WriteLine("**********************************************");

        foreach (var person in results)
        {
            Console.WriteLine($"Name: {person.Name} Surname: {person.Surname} Phone Number: {person.PhoneNumber}");
        }

        Console.WriteLine("\n**********************************************");
    }
    private string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("Input cannot be empty!");
        }
    }
}