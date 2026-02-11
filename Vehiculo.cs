public abstract class Vehiculo
{
    // Atributos privados
    private string placa;
    private int capacidadPasajeros;
    private double velocidadMaxima;
    private double kilometrosRecorridos;

    // Constructor
    public Vehiculo(string placa, int capacidadPasajeros, double velocidadMaxima)
    {
        this.placa = placa;
        this.capacidadPasajeros = capacidadPasajeros;
        this.velocidadMaxima = velocidadMaxima;
        this.kilometrosRecorridos = 0;
    }

    // Propiedades para acceder a los atributos privados
    public string Placa { get { return placa; } }
    public int CapacidadPasajeros { get { return capacidadPasajeros; } }
    public double VelocidadMaxima { get { return velocidadMaxima; } }
    public double KilometrosRecorridos { get { return kilometrosRecorridos; } }

    // Método propio: Recorrer kilómetros
    public void RecorrerKilometros(double km)
    {
        kilometrosRecorridos += km;
        Console.WriteLine($"Vehículo {placa} ha recorrido {km} km. Total: {kilometrosRecorridos} km");
    }

    // Métodos abstractos (las clases hijas DEBEN implementarlos)
    public abstract double CalcularCostoViaje();
    public abstract void MostrarInformacion();
}