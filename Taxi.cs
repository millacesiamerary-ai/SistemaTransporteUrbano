public class Taxi : Vehiculo
{
    private double tarifaBase;
    private double tarifaPorKm;

    public Taxi(string placa, int capacidadPasajeros, double velocidadMaxima, double tarifaBase, double tarifaPorKm)
        : base(placa, capacidadPasajeros, velocidadMaxima)
    {
        this.tarifaBase = tarifaBase;
        this.tarifaPorKm = tarifaPorKm;
    }

    // Implementación: CostoViaje = TarifaBase + (KmRecorridos * TarifaPorKm)
    public override double CalcularCostoViaje()
    {
        return tarifaBase + (KilometrosRecorridos * tarifaPorKm);
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("\n TAXI ");
        Console.WriteLine($"Placa: {Placa}");
        Console.WriteLine($"Capacidad: {CapacidadPasajeros} pasajeros");
        Console.WriteLine($"Velocidad máxima: {VelocidadMaxima} km/h");
        Console.WriteLine($"Kilómetros recorridos: {KilometrosRecorridos} km");
        Console.WriteLine($"Tarifa base: L. {tarifaBase}");
        Console.WriteLine($"Tarifa por km: L. {tarifaPorKm}");
        Console.WriteLine($"Costo total del viaje: L. {CalcularCostoViaje():F2}");
    }
}