namespace CopyingFiles;

public class Program
{
    static void Main()
    {
        Console.Write("Enter the path to the source file: ");
        string sourcePath = Console.ReadLine();
        
        Console.Write("Enter the path to the file where you want to copy the data: ");
        string destinationPath = Console.ReadLine();

        try
        {
            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destinationPath);
                Console.WriteLine($"File has been copied to {destinationPath}.");
            }
            else
                Console.WriteLine("File not found.");
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}