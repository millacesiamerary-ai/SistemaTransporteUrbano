public class BicicletaElectrica : Vehiculo
{
    private double costoEnergiaPorKm;

    public BicicletaElectrica(string placa, int capacidadPasajeros, double velocidadMaxima, double costoEnergiaPorKm)
        : base(placa, capacidadPasajeros, velocidadMaxima)
    {
        this.costoEnergiaPorKm = costoEnergiaPorKm;
    }

    // Implementación: CostoViaje = KmRecorridos * CostoEnergiaPorKm
    public override double CalcularCostoViaje()
    {
        return KilometrosRecorridos * costoEnergiaPorKm;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("\n BICICLETA ELÉCTRICA ");
        Console.WriteLine($"Placa: {Placa}");
        Console.WriteLine($"Capacidad: {CapacidadPasajeros} pasajeros");
        Console.WriteLine($"Velocidad máxima: {VelocidadMaxima} km/h");
        Console.WriteLine($"Kilómetros recorridos: {KilometrosRecorridos} km");
        Console.WriteLine($"Costo energía por km: L. {costoEnergiaPorKm}");
        Console.WriteLine($"Costo total del viaje: L. {CalcularCostoViaje():F2}");
    }
}