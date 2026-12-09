using oop_session04;

Console.WriteLine("Enter the data for the three shipments.");

Console.WriteLine();
Console.WriteLine("-- Standard Shipment --");
var standardData = ReadShipmentBasics();
DeliveryAddress standardAddress = ReadAddress();
StandardShipment standard = new(
    standardData.TrackingCode,
    standardData.Description,
    standardData.Weight,
    standardData.DeliveryFee,
    standardAddress);

Console.WriteLine();
Console.WriteLine("-- Express Shipment --");
var expressData = ReadShipmentBasics();
decimal expressExtraFee = ReadNonNegativeDecimal("Extra Fee (EGP): ");
DeliveryAddress expressAddress = ReadAddress();
ExpressShipment express = new(
    expressData.TrackingCode,
    expressData.Description,
    expressData.Weight,
    expressData.DeliveryFee,
    expressExtraFee,
    expressAddress);

Console.WriteLine();
Console.WriteLine("-- International Shipment --");
var internationalData = ReadShipmentBasics();
string destinationCountry = ReadRequired("Destination Country: ");
decimal customsFee = ReadNonNegativeDecimal("Customs Fee (EGP): ");
DeliveryAddress internationalAddress = ReadAddress();
InternationalShipment international = new(
    internationalData.TrackingCode,
    internationalData.Description,
    internationalData.Weight,
    internationalData.DeliveryFee,
    destinationCountry,
    customsFee,
    internationalAddress);

DeliveryCenter center = new();
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

Console.WriteLine();
Console.WriteLine("All shipments added successfully.");

center.PrintAllShipments();

Console.WriteLine("==========================================");
Console.WriteLine("Tracking Status");

ITrackable[] trackables = { standard, express, international };
foreach (ITrackable trackable in trackables)
{
    DeliveryReport.PrintShipment(trackable);
}

Console.WriteLine("==========================================");
Console.WriteLine("Insurance");

IInsurable[] insurables = { standard, express, international };
foreach (IInsurable insurable in insurables)
{
    DeliveryReport.PrintInsurance(insurable);
}

Console.WriteLine("==========================================");
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

// Reads the fields shared by every shipment, in the original prompt order.
static (string TrackingCode, string Description, decimal Weight, decimal DeliveryFee)
    ReadShipmentBasics()
{
    string trackingCode = ReadRequired("Tracking Code: ");
    string description = ReadRequired("Description: ");
    decimal weight = ReadPositiveDecimal("Weight (KG): ");
    decimal deliveryFee = ReadPositiveDecimal("Delivery Fee (EGP): ");

    return (trackingCode, description, weight, deliveryFee);
}

// Validates that the user enters a non-empty string.
static string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();

        Console.WriteLine("Invalid input: this value cannot be empty. Try again.");
    }
}

// Weight and delivery fee must be numbers greater than zero.
static decimal ReadPositiveDecimal(string prompt) => ReadDecimal(prompt, allowZero: false);

// Extra fees and customs fees may be zero, but never negative.
static decimal ReadNonNegativeDecimal(string prompt) => ReadDecimal(prompt, allowZero: true);

static decimal ReadDecimal(string prompt, bool allowZero)
{
    string errorMessage = allowZero
        ? "Invalid input: enter a number greater than or equal to 0 (for example 0 or 30)."
        : "Invalid input: enter a number greater than 0 (for example 3 or 2.5).";

    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (decimal.TryParse(input, out decimal value) &&
            (allowZero ? value >= 0 : value > 0))
            return value;

        Console.WriteLine(errorMessage);
    }
}

// Building number must be a whole number greater than or equal to zero.
static int ReadBuildingNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value >= 0)
            return value;

        Console.WriteLine("Invalid input: enter a whole number greater than or equal to 0.");
    }
}

// Reads the destination address that every shipment owns.
static DeliveryAddress ReadAddress()
{
    Console.WriteLine("Destination Address:");
    string city = ReadRequired("  City: ");
    string street = ReadRequired("  Street: ");
    int buildingNumber = ReadBuildingNumber("  Building Number: ");

    return new DeliveryAddress(city, street, buildingNumber);
}
