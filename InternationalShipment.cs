namespace OOP_session_5;

public class InternationalShipment : Shipment, IInsurable
{
    private string _destinationCountry;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, address)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("Destination country cannot be empty.", nameof(destinationCountry));

        _destinationCountry = destinationCountry;
        CustomsFee = customsFee;
        TrackingStatus = "Delivered";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment\n");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report for {TrackingCode} ({DestinationCountry}): Customs Fee = {CustomsFee} EGP");
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}
