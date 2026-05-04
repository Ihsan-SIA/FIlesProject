namespace FIlesProject;

public class Menu
{
    public void MainMenu()
    {
        Console.WriteLine("Welcome to the contact app. Click any button to continue");
        Console.ReadLine();

        Console.WriteLine("Choose any option below:\n1 to create a contact\n2 to view your contacts \n3 to edit your contacts\n4 to delete contacts\n9 to exit app");
        int option = 0;
        while (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Invalid input, please try again");
        }
        switch (option)
        {
            case 1:
                ContactDetails contactDetails = new();
                Console.WriteLine("Let's create a contact for you");
                Console.WriteLine("First create your contact folder here:");

                Console.WriteLine("Contact name:");
                contactDetails.Name = Console.ReadLine()!;

                Console.WriteLine("Email:");
                contactDetails.Email = Console.ReadLine()!;

                Console.WriteLine("Address: ");
                contactDetails.Address = Console.ReadLine()!;

                Console.WriteLine("Phone number");
                long phoneNo = 0;
                while (!long.TryParse(Console.ReadLine(), out phoneNo))
                {
                    Console.WriteLine("Invalid input, please input a correct value");
                }
                contactDetails.PhoneNo = phoneNo;
                Contact contact = new();

                contact.CreateContact(contactDetails);




                Console.WriteLine("Phone number");
                break;
            //write the remaining case blocks
            default:
                Console.WriteLine("This is case nothing");
                break;
        }
    }
}