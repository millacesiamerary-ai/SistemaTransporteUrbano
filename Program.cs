// CESIA MERARI GAMEZ MILLA
// 20231900212

Console.WriteLine("");
Console.WriteLine("SISTEMA DE GESTIÓN DE TRANSPORTE URBANO");
Console.WriteLine("Nombre: CESIA GAMEZ");
Console.WriteLine("Cuenta:20231900212");
Console.WriteLine("\n");

// Crear instancias de cada vehículo
BusUrbano bus = new BusUrbano("BUS-001", 40, 80, 5.0);
Taxi taxi = new Taxi("TAXI-123", 4, 120, 30.0, 8.0);
BicicletaElectrica bici = new BicicletaElectrica("BICI-007", 1, 25, 2.0);

// PRIMER VIAJE: 10 kilómetros
Console.WriteLine("\n PRIMER VIAJE: 10 KILÓMETROS ");
bus.RecorrerKilometros(10);
taxi.RecorrerKilometros(10);
bici.RecorrerKilometros(10);

// SEGUNDO VIAJE: 30 kilómetros
Console.WriteLine("\n SEGUNDO VIAJE: 30 KILÓMETROS ");
bus.RecorrerKilometros(30);
taxi.RecorrerKilometros(30);
bici.RecorrerKilometros(30);

// Mostrar información final de todos los vehículos
Console.WriteLine("\n\n");
Console.WriteLine("RESUMEN FINAL DE COSTOS");
Console.WriteLine("");

bus.MostrarInformacion();
taxi.MostrarInformacion();
bici.MostrarInformacion();

Console.WriteLine("\n");
Console.ReadKey();