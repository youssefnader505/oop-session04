namespace oop_session04;

// Sealed: a completed shipment is final and cannot be inherited.
public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
{
    public DateTime CompletedOn { get; }

    public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DateTime completedOn,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        CompletedOn = completedOn;
    }

    public override string ShipmentType => "Completed Shipment";

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description : {Description}");
        Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {Format(EstimatedCost)} EGP");
        Console.WriteLine($"Completed On : {CompletedOn:yyyy-MM-dd}");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
