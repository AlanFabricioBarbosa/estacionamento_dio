class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Seja bem vindo ao sistema de estacionamento!\nDigite o preço inicial:");
        decimal initialPrice = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine("Agora digite o preço por hora:");
        decimal pricePerHour = Convert.ToDecimal(Console.ReadLine());

        ParkingLot es = new ParkingLot(initialPrice, pricePerHour);
        bool showMenu = true;

        while (showMenu)
        {
            Console.Clear();
            Console.WriteLine("Digite a sua opção:");
            Console.WriteLine("1 - Cadastrar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("4 - Encerrar");

            switch (Console.ReadLine())
            {
                case "1":
                    es.AddVehicle();
                    break;
                case "2":
                    es.RemoveVehicle();
                    break;
                case "3":
                    es.ListVehicles();
                    break;
                case "4":
                    showMenu = false;
                    break;
                default:
                    Console.WriteLine("Opção inválida");
                    break;
            }
            Console.WriteLine("Pressione uma tecla para continuar");
            Console.ReadLine();
        }
        Console.WriteLine("O programa se encerrou");
    }
}