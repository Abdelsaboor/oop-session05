namespace OOP_session_5;

public abstract partial class Shipment
{
    public string TrackingStatus { get; protected set; } = "In Transit";

    public virtual string GetTrackingStatus()
    {
        if (string.Equals(TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase))
            return $"Shipment {TrackingCode} has been Delivered.";

        return $"Shipment {TrackingCode} is {TrackingStatus}.";
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
            return;

        TrackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }

    partial void OnTrackingStatusChanged(string newStatus);
}
