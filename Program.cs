namespace OOP_session_5;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part 01

        // Q1 Object Copying:
        // a) Assigning one object variable to another copies the reference, so both variables point to the same object.
        // b) No, it does not create a new object in memory; both variables share the same instance.
        // c) Copying a reference shares the same object, while copying an object creates an independent new instance.

        // Q2 Shallow Copy vs Deep Copy:
        // a) A Shallow Copy duplicates the object and value-type fields, while reference-type members still point to the same objects.
        // b) A Deep Copy duplicates the object and creates independent copies of all referenced objects.
        // c) Reference-type members remain shared between the original and the shallow copy.
        // d) Reference-type members point to separate newly created objects in the deep copy.
        // e) Deep Copy is safer when a shipment has a mutable DeliveryAddress and changing the copied address must not affect the original.

        // Q3 Static Members:
        // a) A static field belongs to the class and is shared across all objects, while an instance field belongs to each object.
        // b) A static method belongs to the class itself and cannot directly access instance members without an object reference.
        // c) A static constructor initializes static data and executes automatically once before the class is first used.
        // d) A static class contains only static members and cannot be instantiated with new.

        // Q4 Extension Methods:
        // a) An extension method adds new methods to an existing type without modifying its code or inheriting from it.
        // b) The "this" keyword must be used before the first parameter.
        // c) It must be declared inside a top-level non-generic static class.
        // d) No, it can only access public/accessible members of the extended type.

        // Q5 Partial Classes and Partial Methods:
        // a) A partial class splits one class definition across multiple files using the partial keyword.
        // b) To organize large classes by responsibility (e.g. core shipment vs tracking) and keep files clean.
        // c) A partial method is declared in one part of a partial class and optionally implemented in another part.
        // d) If it has no implementation, the compiler removes both its declaration and calls at compile time.

        #endregion

        #region Part 02

        Console.WriteLine("Enter Standard Shipment Data");
        string standardCode = ReadText("Tracking Code: ");
        string standardDescription = ReadText("Description: ");
        decimal standardWeight = ReadDecimal("Weight: ");
        decimal standardFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress standardAddress = ReadAddress();

        Console.WriteLine("\nEnter Express Shipment Data");
        string expressCode = ReadText("Tracking Code: ");
        string expressDescription = ReadText("Description: ");
        decimal expressWeight = ReadDecimal("Weight: ");
        decimal expressFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress expressAddress = ReadAddress();
        decimal extraFee = ReadDecimal("Extra Fee: ", allowZero: true);

        Console.WriteLine("\nEnter International Shipment Data");
        string internationalCode = ReadText("Tracking Code: ");
        string internationalDescription = ReadText("Description: ");
        decimal internationalWeight = ReadDecimal("Weight: ");
        decimal internationalFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress internationalAddress = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadDecimal("Customs Fee: ", allowZero: true);

        string newCopyCity = ReadText("\nEnter New City for Copy Test: ");
        string originalCity = standardAddress.City;

        Console.WriteLine();
        DeliveryUtilities.PrintSystemTitle();
        Console.WriteLine();

        _ = Shipment.GetTotalShipmentsCreated();
        Console.WriteLine();

        DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
        Console.WriteLine();

        StandardShipment shipment1 = new StandardShipment(
            standardCode, standardDescription, standardWeight, standardFee, standardAddress);
        Console.WriteLine("Standard Shipment Created");

        ExpressShipment shipment2 = new ExpressShipment(
            expressCode, expressDescription, expressWeight, expressFee, expressAddress, extraFee);
        Console.WriteLine("Express Shipment Created");

        InternationalShipment shipment3 = new InternationalShipment(
            internationalCode, internationalDescription, internationalWeight, internationalFee,
            internationalAddress, country, customsFee);
        Console.WriteLine("International Shipment Created");

        Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

        DeliveryCenter center = new DeliveryCenter("Delivery Center");
        center.AddShipment(shipment1);
        center.AddShipment(shipment2);
        center.AddShipment(shipment3);

        DeliveryUtilities.PrintSystemTitle("Object Copying");
        Shipment assignedShipment = shipment1;
        Console.WriteLine($"\nOriginal Shipment : {shipment1.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
        Console.WriteLine($"\nSame Object : {ReferenceEquals(shipment1, assignedShipment)}\n");

        Shipment methodCopy = shipment1.CopyShipment();
        methodCopy.Address.City = newCopyCity;

        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine("Shallow Copy");
        DeliveryUtilities.PrintSubSeparator();
        Shipment shallowCopy = shipment1.ShallowCopy();
        Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Address.City}");
        Console.WriteLine($"Copied Shipment Address : {shallowCopy.Address.City}");
        Console.WriteLine("\nChanging copied shipment address...");
        shallowCopy.Address.City = newCopyCity;
        Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Address.City}");
        Console.WriteLine($"Copied Shipment Address : {shallowCopy.Address.City}");
        Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Address, shallowCopy.Address)}\n");

        shipment1.Address.City = originalCity;

        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine("Deep Copy");
        DeliveryUtilities.PrintSubSeparator();
        Shipment deepCopy = shipment1.DeepCopy();
        Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Address.City}");
        Console.WriteLine($"Copied Shipment Address : {deepCopy.Address.City}");
        Console.WriteLine("\nChanging copied shipment address...");
        deepCopy.Address.City = newCopyCity;
        Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Address.City}");
        Console.WriteLine($"Copied Shipment Address : {deepCopy.Address.City}");
        Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Address, deepCopy.Address)}\n");

        DeliveryUtilities.PrintSystemTitle("Extension Methods");
        Console.WriteLine();
        Console.WriteLine(shipment1.GetSummary());
        Console.WriteLine(shipment2.GetSummary());
        Console.WriteLine(shipment3.GetSummary());
        Console.WriteLine($"\n{shipment1.TrackingCode} Is Delivered : {shipment1.IsDelivered()}");
        Console.WriteLine($"{shipment3.TrackingCode} Is Delivered : {shipment3.IsDelivered()}\n");

        DeliveryUtilities.PrintSystemTitle("Tracking Status");
        Console.WriteLine();
        shipment1.UpdateTrackingStatus("Out For Delivery");
        Console.WriteLine();

        DeliveryUtilities.PrintSystemTitle("Static Utilities");
        Console.WriteLine();
        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine("Delivery Center");
        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

        DeliveryUtilities.PrintSystemTitle("Partial Method");
        Console.WriteLine();
        shipment2.UpdateTrackingStatus("Delivered");
        Console.WriteLine();

        DeliveryUtilities.PrintSystemTitle("Assignment Completed");

        #endregion
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");
        int buildingNumber = ReadInt("Building Number: ");
        return new DeliveryAddress(city, street, buildingNumber);
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Please enter a valid non-empty value.");
        }
    }

    static decimal ReadDecimal(string prompt, bool allowZero = false)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && (allowZero ? value >= 0 : value > 0))
                return value;

            Console.WriteLine(allowZero
                ? "Please enter a number greater than or equal to 0."
                : "Please enter a number greater than 0.");
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.WriteLine("Please enter a valid whole number greater than 0.");
        }
    }
}
