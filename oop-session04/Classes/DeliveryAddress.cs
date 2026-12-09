namespace oop_session04;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";

    public override string ToString() => GetFullAddress();
}
