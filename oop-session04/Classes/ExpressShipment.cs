namespace oop_session04;

// Estimated cost includes the delivery fee, weight-based cost, and extra fee.
public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get => extraFee;
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        decimal extraFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override string ShipmentType => "Express Shipment";

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee : {Format(ExtraFee)} EGP");
        Console.WriteLine($"Estimated Cost: {Format(EstimatedCost)} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

    // Insurance is 8% of the estimated cost.
    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}
