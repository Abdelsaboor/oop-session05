namespace OOP_session_5;

public class StandardShipment : Shipment, IInsurable
{
    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address)
        : base(trackingCode, description, weight, deliveryFee, address)
    {
        TrackingStatus = "In Transit";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
