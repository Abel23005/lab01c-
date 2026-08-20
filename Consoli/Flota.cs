using System;
using System.Collections.Generic;

public class Flota
{
    private List<Vehiculo> vehiculos;

    public Flota()
    {
        vehiculos = new List<Vehiculo>();
    }

    public void AgregarVehiculo(Vehiculo vehiculo)
    {
        vehiculos.Add(vehiculo);
    }

    public void MostrarFlota()
    {
        Console.WriteLine("\n===== INFORMACION DE LA FLOTA =====");

        foreach (Vehiculo vehiculo in vehiculos)
        {
            vehiculo.MostrarInformacion();
            Console.WriteLine("----------------------------");
        }
    }
}