namespace OOP_session_5;

public static class DeliveryUtilities
{
    public static void PrintSeparator()
    {
        Console.WriteLine("==========================================");
    }

    public static void PrintSubSeparator()
    {
        Console.WriteLine("------------------------------------------");
    }

    public static void PrintSystemTitle()
    {
        PrintSystemTitle("Smart Delivery Management System");
    }

    public static void PrintSystemTitle(string title)
    {
        PrintSeparator();
        Console.WriteLine(title);
        PrintSeparator();
    }
}
