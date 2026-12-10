namespace OOP_session_5;

public class DeliveryCenter
{
    private readonly Shipment?[] _shipments = new Shipment?[20];

    public string CenterName { get; set; }
    public Driver? Driver { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    public Shipment? this[int index]
    {
        get => index >= 0 && index < _shipments.Length ? _shipments[index] : null;
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    public Shipment? this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return null;

            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || string.IsNullOrWhiteSpace(shipment.TrackingCode))
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
            {
                for (int j = i; j < _shipments.Length - 1; j++)
                {
                    _shipments[j] = _shipments[j + 1];
                }

                _shipments[_shipments.Length - 1] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        DeliveryUtilities.PrintSystemTitle(CenterName);

        if (Driver != null)
        {
            Console.WriteLine($"\nDriver : {Driver.FullName}");
        }

        bool printedFirst = false;
        foreach (Shipment? shipment in _shipments)
        {
            if (shipment != null)
            {
                if (printedFirst)
                {
                    Console.WriteLine();
                    DeliveryUtilities.PrintSubSeparator();
                }

                Console.WriteLine();
                shipment.PrintShipment();
                printedFirst = true;
            }
        }
    }

    public void PrintTrackingStatuses()
    {
        Console.WriteLine("Tracking Status");
        foreach (Shipment? shipment in _shipments)
        {
            if (shipment is ITrackable trackable)
            {
                Console.WriteLine();
                DeliveryReport.PrintShipment(trackable);
            }
        }
    }
}
