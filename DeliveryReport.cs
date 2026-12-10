namespace OOP_session_5;

public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        string typeName = shipment.GetType().Name.Replace("Shipment", " Shipment");
        Console.WriteLine($"{typeName} Insurance : {shipment.CalculateInsurance():F2} EGP");
    }
}
