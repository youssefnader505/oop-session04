namespace oop_session04;

public abstract class Shipment
{
    private string trackingCode = "UNKNOWN";
    private string description = "Unknown";
    private decimal weight = 1;
    private decimal deliveryFee = 50;

    public static readonly DeliveryAddress DefaultDestination =
        new DeliveryAddress("Cairo", "Unknown Street", 0);

    public string TrackingCode
    {
        get => trackingCode;
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }

    public string Description
    {
        get => description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get => weight;
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // Creates a shipment with default values, apart from its tracking code.
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, DefaultDestination)
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public abstract string ShipmentType { get; }

    public abstract decimal EstimatedCost { get; }

    public abstract void PrintShipment();

    // Method overloading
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

    public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee;

    protected static string Format(decimal value) =>
        value.ToString("0.##");
}
