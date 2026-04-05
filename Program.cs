using System;

namespace SerializationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            XmlService xmlService = new XmlService();
            PCCollection currentCollection = null;

            while (true)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Create 10 objects and print them");
                Console.WriteLine("2. Serialize objects to XML");
                Console.WriteLine("3. Read XML file and print its content");
                Console.WriteLine("4. Deserialize objects from XML and print them");
                Console.WriteLine("5. Find all Model attributes using XDocument");
                Console.WriteLine("6. Find all Model attributes using XmlDocument");
                Console.WriteLine("7. Update attribute using XDocument");
                Console.WriteLine("8. Update attribute using XmlDocument");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        currentCollection = xmlService.CreateTenPCs();
                        xmlService.PrintPCs(currentCollection);
                        break;

                    case "2":
                        if (currentCollection == null)
                        {
                            Console.WriteLine("First create the objects.");
                        }
                        else
                        {
                            xmlService.SerializeToXml(currentCollection);
                        }
                        break;

                    case "3":
                        xmlService.ReadXmlFile();
                        break;

                    case "4":
                        PCCollection deserializedCollection = xmlService.DeserializeFromXml();

                        if (deserializedCollection != null)
                        {
                            xmlService.PrintPCs(deserializedCollection);
                        }
                        break;
                    case "5":
                        xmlService.FindAllModelsWithXDocument();
                        break;
                    case "6":
                        xmlService.FindAllModelsWithXmlDocument();
                        break;
                    case "7":
                        Console.Write("Enter attribute name: ");
                        string xAttributeName = Console.ReadLine();

                        Console.Write("Enter element number: ");
                        int xElementNumber = int.Parse(Console.ReadLine());

                        Console.Write("Enter new value: ");
                        string xNewValue = Console.ReadLine();

                        xmlService.UpdateAttributeWithXDocument(xAttributeName, xElementNumber, xNewValue);
                        break;
                    case "8":
                        Console.Write("Enter attribute name: ");
                        string xmlAttributeName = Console.ReadLine();

                        Console.Write("Enter element number: ");
                        int xmlElementNumber = int.Parse(Console.ReadLine());

                        Console.Write("Enter new value: ");
                        string xmlNewValue = Console.ReadLine();

                        xmlService.UpdateAttributeWithXmlDocument(xmlAttributeName, xmlElementNumber, xmlNewValue);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}