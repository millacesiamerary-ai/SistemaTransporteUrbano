public class BusUrbano : Vehiculo
{
    private double tarifaPorKm;

    public BusUrbano(string placa, int capacidadPasajeros, double velocidadMaxima, double tarifaPorKm)
        : base(placa, capacidadPasajeros, velocidadMaxima)
    {
        this.tarifaPorKm = tarifaPorKm;
    }

    // Implementación: CostoViaje = KmRecorridos * TarifaPorKm
    public override double CalcularCostoViaje()
    {
        return KilometrosRecorridos * tarifaPorKm;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("\n BUS URBANO ");
        Console.WriteLine($"Placa: {Placa}");
        Console.WriteLine($"Capacidad: {CapacidadPasajeros} pasajeros");
        Console.WriteLine($"Velocidad máxima: {VelocidadMaxima} km/h");
        Console.WriteLine($"Kilómetros recorridos: {KilometrosRecorridos} km");
        Console.WriteLine($"Tarifa por km: L. {tarifaPorKm}");
        Console.WriteLine($"Costo total del viaje: L. {CalcularCostoViaje():F2}");
    }
}