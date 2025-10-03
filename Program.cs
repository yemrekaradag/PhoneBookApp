using System.Text;

namespace PhoneBookApp;


class Program
{
    static void Main(string[] args)
    {
        Initialize();
    }

    static void Initialize()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var service = new PhoneBookService();
        service.SeedData();

        while (true)
        {
            Console.WriteLine("\nPlease select the action you want to perform :)");
            Console.WriteLine("*******************************************");
            Console.WriteLine("(1) Save new number");
            Console.WriteLine("(2) Delete a number");
            Console.WriteLine("(3) Update a number");
            Console.WriteLine("(4) List Phone Book");
            Console.WriteLine("(5) Search");
            Console.WriteLine("(0) Exit");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input, try again.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    service.SaveNumber();
                    break;
                case 2:
                    service.DeleteNumber();
                    break;
                case 3:
                    service.UpdateNumber();
                    break;
                case 4:
                    service.ListAllNumbers();
                    break;
                case 5:
                    service.Search();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Please select between 0-5");
                    break;
            }
        }
    }
}
