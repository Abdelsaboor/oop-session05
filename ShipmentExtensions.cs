namespace OOP_session_5;

public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        string typeName = shipment.GetType().Name.Replace("Shipment", "");
        return $"{shipment.TrackingCode} | {typeName} | {shipment.Weight} KG | {shipment.TrackingStatus}";
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
    }
}
