using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Automovil auto1 = new Automovil(
            "Toyota",
            "Corolla",
            2022,
            "Gasolina"
        );

        Camion camion1 = new Camion(
            "Volvo",
            "FH",
            2020,
            15.5
        );

        Flota flota = new Flota();

        flota.AgregarVehiculo(auto1);
        flota.AgregarVehiculo(camion1);

        List<Vehiculo> vehiculos = new List<Vehiculo>();

        vehiculos.Add(auto1);
        vehiculos.Add(camion1);

        int opcion;

        do
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine("       MENU PRINCIPAL");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Mostrar información de vehículos");
            Console.WriteLine("2. Calcular costo de viaje");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: ingrese solamente un número.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    flota.MostrarFlota();
                    break;

                case 2:
                    CalcularCosto(vehiculos);
                    break;

                case 3:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 3);
    }

    static void CalcularCosto(List<Vehiculo> vehiculos)
    {
        Console.WriteLine("\n===== SELECCIONAR VEHICULO =====");

        for (int i = 0; i < vehiculos.Count; i++)
        {
            Console.WriteLine(
                (i + 1) + ". " +
                vehiculos[i].GetType().Name + " - " +
                vehiculos[i].ObtenerMarca() + " " +
                vehiculos[i].ObtenerModelo()
            );
        }

        Console.Write("Seleccione un vehículo: ");

        int seleccion;

        if (!int.TryParse(Console.ReadLine(), out seleccion))
        {
            Console.WriteLine("Error: ingrese solamente un número.");
            return;
        }

        if (seleccion < 1 || seleccion > vehiculos.Count)
        {
            Console.WriteLine("Vehículo no válido.");
            return;
        }

        Console.Write("Ingrese la distancia del viaje en kilómetros: ");

        double distancia;

        if (!double.TryParse(Console.ReadLine(), out distancia))
        {
            Console.WriteLine("Error: ingrese una distancia válida.");
            return;
        }

        if (distancia <= 0)
        {
            Console.WriteLine("La distancia debe ser mayor que 0.");
            return;
        }

        Vehiculo vehiculoSeleccionado =
            vehiculos[seleccion - 1];

        double costo =
            vehiculoSeleccionado.CalcularCostoViaje(distancia);

        Console.WriteLine("\n===== RESULTADO =====");

        Console.WriteLine(
            "Vehículo: " +
            vehiculoSeleccionado.GetType().Name
        );

        Console.WriteLine(
            "Marca: " +
            vehiculoSeleccionado.ObtenerMarca()
        );

        Console.WriteLine(
            "Modelo: " +
            vehiculoSeleccionado.ObtenerModelo()
        );

        Console.WriteLine(
            "Distancia: " +
            distancia +
            " km"
        );

        Console.WriteLine(
            "Costo del viaje: S/ " +
            costo.ToString("F2")
        );
    }
}