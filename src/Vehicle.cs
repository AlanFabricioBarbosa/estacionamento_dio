public class Vehicle
{
    public string LicensePlate { get; private set; }
    public string Model { get; private set; }
    public DateTime EntryTime { get; private set; }

    public Vehicle(string licensePlate, string model)
    {
        LicensePlate = licensePlate.ToUpper();
        Model = model;
        EntryTime = DateTime.Now;
    }
}