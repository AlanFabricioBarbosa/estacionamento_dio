public class ParkingLot
{
    private decimal initialPrice;
    private decimal pricePerHour;
    private List<Vehicle> parkedVehicles;

    public ParkingLot(decimal initialPrice, decimal pricePerHour)
    {
        this.initialPrice = initialPrice;
        this.pricePerHour = pricePerHour;
        this.parkedVehicles = new List<Vehicle>();
    }

    public void AddVehicle()
    {
        Console.WriteLine("--- Adicionar Veículo ---");
        Console.Write("Digite a placa do veículo: ");
        string? plate = Console.ReadLine();
        Console.Write("Digite o modelo do veículo: ");
        string? model = Console.ReadLine();

        if (!string.IsNullOrEmpty(plate) && !string.IsNullOrEmpty(model))
        {
            if (parkedVehicles.Any(v => v.LicensePlate == plate.ToUpper()))
            {
                Console.WriteLine("\nErro: Veículo com esta placa já está estacionado.");
            }
            else
            {
                Vehicle newVehicle = new Vehicle(plate, model);
                parkedVehicles.Add(newVehicle);
                Console.WriteLine($"\nVeículo {newVehicle.Model} (Placa: {newVehicle.LicensePlate}) adicionado com sucesso!");
            }
        }
        else
        {
            Console.WriteLine("\nErro: Placa ou modelo inválido.");
        }
    }

    public void RemoveVehicle()
    {
        Console.WriteLine("--- Remover Veículo ---");
        Console.Write("Digite a placa do veículo a ser removido: ");
        string? plate = Console.ReadLine();

        if (!string.IsNullOrEmpty(plate))
        {
            Vehicle? vehicleToRemove = parkedVehicles.FirstOrDefault(v => v.LicensePlate == plate.ToUpper());
            if (vehicleToRemove != null)
            {
                TimeSpan timeParked = DateTime.Now - vehicleToRemove.EntryTime;
                int hoursToCharge = (int)Math.Ceiling(timeParked.TotalHours);
                decimal totalPrice = initialPrice + (pricePerHour * hoursToCharge);
                parkedVehicles.Remove(vehicleToRemove);
                Console.WriteLine($"\nO veículo {vehicleToRemove.LicensePlate} foi removido e o preço total foi de: R$ {totalPrice:F2}");
            }
            else
            {
                Console.WriteLine("\nDesculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente.");
            }
        }
        else
        {
            Console.WriteLine("\nErro: Placa inválida.");
        }
    }

    public void ListVehicles()
    {
        if (parkedVehicles.Any())
        {
            Console.WriteLine("Os veículos estacionados são:");
            foreach (var vehicle in parkedVehicles)
            {
                Console.WriteLine($"- {vehicle.Model} | Placa: {vehicle.LicensePlate}");
            }
        }
        else
        {
            Console.WriteLine("Não há veículos estacionados.");
        }
    }
}