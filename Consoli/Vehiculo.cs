public class Vehiculo
{
    private string Marca;
    private string Modelo;
    private int Año;

    public Vehiculo(string marca, string modelo, int año)
    {
        Marca = marca;
        Modelo = modelo;
        Año = año;
    }

    public virtual void MostrarInformacion()
    {
        Console.WriteLine("Marca: " + Marca);
        Console.WriteLine("Modelo: " + Modelo);
        Console.WriteLine("Año: " + Año);
    }

    public virtual double CalcularCostoViaje(double distancia)
    {
        return 0;
    }

    public string ObtenerMarca()
    {
        return Marca;
    }

    public string ObtenerModelo()
    {
        return Modelo;
    }
}