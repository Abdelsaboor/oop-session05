namespace OOP_session_5;

public class ExpressShipment : Shipment, IInsurable
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, address)
    {
        ExtraFee = extraFee;
        TrackingStatus = "Out For Delivery";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment\n");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}
