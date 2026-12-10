namespace OOP_session_5;

public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, address, destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine($"Priority Customs Report for {TrackingCode} ({DestinationCountry}): Customs Fee = {CustomsFee} EGP");
    }
}
