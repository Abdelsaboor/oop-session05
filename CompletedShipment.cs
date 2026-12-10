namespace OOP_session_5;

public sealed class CompletedShipment : Shipment, IInsurable
{
    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address)
        : base(trackingCode, description, weight, deliveryFee, address)
    {
        TrackingStatus = "Delivered";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment\n");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
