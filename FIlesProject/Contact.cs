namespace FIlesProject;
public class Contact
{
    public string DesktopPath { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    public string ContactFolder { get; set; } = string.Empty;
    public Contact()
    {

    }

    public void CreateContact(ContactDetails contactDetails)
    {
        string contactFolder = Path.Combine(DesktopPath, "Contact Folder");
        ContactFolder = contactFolder;

        Console.WriteLine("Type the name of your contact file here (all your contacts are stored here as .txt type): ");
        string fileName = $"{ContactFolder}/{Console.ReadLine()}.txt";
        //string fileName = Path.Combine(DesktopPath, Console.ReadLine()!, ".txt");

        var createFile = File.Exists(fileName) ? null : File.Create(fileName);
        if (createFile is not null) createFile.Close();

        File.WriteAllText(fileName, contactDetails); //find your way to solve this
    }

    //put method to update contact
    //put method to delete contact
    //put method to view contact
    //put a method that can add bulk contacts (add multiple contacts at once)
    //also add a method that will create contact but the method must not be void
}
