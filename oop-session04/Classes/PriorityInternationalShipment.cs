namespace oop_session04;

public class PriorityInternationalShipment : InternationalShipment
{
    private string priorityLevel = "Normal";

    public string PriorityLevel
    {
        get => priorityLevel;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                priorityLevel = value;
        }
    }

    public PriorityInternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        string destinationCountry,
        decimal customsFee,
        string priorityLevel,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, destination)
    {
        PriorityLevel = priorityLevel;
    }

    public sealed override string GenerateCustomsReport() =>
        base.GenerateCustomsReport() + $" Priority level: {PriorityLevel} (fast-track clearance).";
}
