using System;

// Clase abstracta: No se pueden crear instancias directas [4]
public abstract class LLamada
{
    // Atributos protegidos para que las clases hijas puedan acceder [5]
    protected string numOrigen;
    protected string numDestino;
    protected double duracion;

    public LLamada(string origen, string destino, double duracion)
    {
        this.numOrigen = origen;
        this.numDestino = destino;
        this.duracion = duracion;
    }

    public string NumOrigen => numOrigen;
    public string NumDestino => numDestino;
    public double Duracion => duracion;

    // Método abstracto: cada tipo de llamada implementará su propio cálculo [4]
    public abstract double CalcularPrecio();

    public override string ToString()
    {
        return $"Origen: {numOrigen}, Destino: {numDestino}, Duración: {duracion}s";
    }
}

public class LLamadaLocal : LLamada
{
    private double precio = 0.15; // 15 céntimos [1]

    public LLamadaLocal(string origen, string destino, double duracion) 
        : base(origen, destino, duracion) { }

    public override double CalcularPrecio() => duracion * precio;

    public override string ToString() => base.ToString() + $" (Local) - Coste: {CalcularPrecio():F2}";
}

public enum Franja { Franja_1, Franja_2, Franja_3 }

public class LLamadaProvincial : LLamada
{
    private Franja franja;

    public LLamadaProvincial(string origen, string destino, double duracion, Franja franja) 
        : base(origen, destino, duracion)
    {
        this.franja = franja;
    }

    public override double CalcularPrecio()
    {
        double coste = franja switch
        {
            Franja.Franja_1 => 0.20,
            Franja.Franja_2 => 0.25,
            _ => 0.30
        };
        return duracion * coste;
    }

    public override string ToString() => base.ToString() + $" (Provincial, {franja}) - Coste: {CalcularPrecio():F2}";
}

public class Centralita
{
    private int cont; // Contador de llamadas [2]
    private double acum; // Acumulador de facturación [2]

    public int TotalLlamadas => cont;
    public double TotalFacturado => acum;

    public void RegistrarLlamada(LLamada llamada)
    {
        cont++;
        acum += llamada.CalcularPrecio();
        Console.WriteLine("Registrando llamada: " + llamada.ToString());
    }

    public void MostrarInforme()
    {
        Console.WriteLine("\n--- INFORME CENTRALITA ---");
        Console.WriteLine($"Total llamadas: {cont}");
        Console.WriteLine($"Facturación total: {acum:F2} céntimos");
    }
}

class Practica2
{
    static void Main()
    {
        Centralita miCentralita = new Centralita();

        // Creamos diferentes tipos de llamadas (Polimorfismo en acción)
        LLamada l1 = new LLamadaLocal("8095551234", "8095555678", 60);
        LLamada l2 = new LLamadaProvincial("8095551234", "8294440000", 30, Franja.Franja_1);
        LLamada l3 = new LLamadaLocal("8291112222", "8091113333", 100);
        LLamada l4 = new LLamadaProvincial("8090001111", "8498887777", 45, Franja.Franja_3);

        // Registro de llamadas
        miCentralita.RegistrarLlamada(l1);
        miCentralita.RegistrarLlamada(l2);
        miCentralita.RegistrarLlamada(l3);
        miCentralita.RegistrarLlamada(l4);

        // Mostrar informe final
        miCentralita.MostrarInforme();
    }
}