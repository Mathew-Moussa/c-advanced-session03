DeliveryCenter center = new DeliveryCenter();
#region q1
splitter(1);
//a
//copy is independent (value type)
//the original doesn't change
DeliveryAddress address1 = new DeliveryAddress("Alex", "Moharem Bek Street", 15);
DeliveryAddress address2 = address1;
address2.City = "Cairo";
Console.WriteLine(address1.City);
Console.WriteLine(address2.City);
//b
//only the reference is copied (reference type)
//both variables point to the same object
//change by one variable appears in the other
Customer customer1 = new Customer();
customer1.Name = "Ahmed";
Customer customer2 = customer1;
customer2.Name = "Mohamed";
Console.WriteLine(customer1.Name);
Console.WriteLine(customer2.Name);
#endregion
#region q2
splitter(2);
//a
//fields are public, anyone can change them directly
//no validation (weight and fee can be negative, description can be empty)
//no control over read/write (can't make it read only)
//b
//private fields + public properties
//validate the value in the setter
//control read/write (read only, private set)
//the object always stays valid
Console.WriteLine("commented");
#endregion
#region q3
splitter(3);
DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
DeliveryAddress copied = original;
copied.Street = "Makram Ebeid Street";
copied.BuildingNumber = 20;
Console.WriteLine($"Original Address: {original.GetFullAddress()}");
Console.WriteLine($"Copied Address: {copied.GetFullAddress()}");
//original didn't change
#endregion
#region q4
splitter(4);
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Enter Shipment {i} Data");
    Console.Write("TrackingCode: ");
    string trackingCode = Console.ReadLine();
    Console.Write("Description: ");
    string description = Console.ReadLine();
    Console.Write("Weight: ");
    double weight = double.Parse(Console.ReadLine());
    Console.Write("DeliveryFee: ");
    decimal deliveryFee = decimal.Parse(Console.ReadLine());
    Console.Write("City: ");
    string city = Console.ReadLine();
    Console.Write("Street: ");
    string street = Console.ReadLine();
    Console.Write("Building Number: ");
    int buildingNumber = int.Parse(Console.ReadLine());

    DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
    Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);
    if (center.AddShipment(shipment))
        Console.WriteLine("Shipment added successfully.");
    else
        Console.WriteLine("Delivery center is full.");
}
Console.WriteLine("--- All Shipments ---");
for (int i = 0; i < 3; i++)
{
    center[i].PrintShipment();
}
Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine();
Shipment found = center[searchCode];
if (found != null)
{
    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
}
else
{
    Console.WriteLine("Shipment not found.");
}
#endregion
void splitter(int counter)
{
    Console.WriteLine($"############q{counter}############");
}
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
    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}
public class Customer
{
    public string Name;
}
public class Shipment
{
    private string _trackingCode = "Unknown";
    private string _description = "Unknown";
    private double _weight = 1;
    private decimal _deliveryFee = 50;

    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }
    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }
    public DeliveryAddress Destination { get; set; }
    public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }
    public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }
    public void PrintShipment()
    {
        Console.WriteLine($"TrackingCode: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
public class DeliveryCenter
{
    private Shipment[] _shipments = new Shipment[10];

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    return _shipments[i];
            }
            return null;
        }
    }
    public bool AddShipment(Shipment shipment)
    {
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
}