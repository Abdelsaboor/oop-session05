namespace OOP_session_5;

public abstract partial class Shipment : ITrackable
{
    public static int TotalShipmentsCreated;

    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public string TrackingCode { get; }

    public string Description
    {
        get => _description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Address { get; set; }

    public DeliveryAddress Destination
    {
        get => Address;
        set => Address = value;
    }

    public abstract decimal EstimatedCost { get; }

    protected Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    protected Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress address)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Tracking code cannot be empty.", nameof(trackingCode));

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Address = address;

        TotalShipmentsCreated++;
    }

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    public Shipment CopyShipment()
    {
        return DeepCopy();
    }

    public Shipment ShallowCopy()
    {
        return (Shipment)MemberwiseClone();
    }

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        copy.Address = new DeliveryAddress(Address.City, Address.Street, Address.BuildingNumber);
        return copy;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    public abstract void PrintShipment();

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
}
