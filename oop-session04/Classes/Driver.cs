namespace oop_session04;

// Represents a driver that can exist independently of a delivery center (aggregation).
public class Driver
{
    public string DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(string driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
