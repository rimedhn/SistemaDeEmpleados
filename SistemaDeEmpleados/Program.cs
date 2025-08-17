
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Thread.CurrentThread.CurrentCulture = new CultureInfo("es-HN");

        Gerente gerente = new Gerente("Marta Lopez", 101, 50000, 10000);

        gerente.MostrarInformacion();
        Console.WriteLine($"Salario Anual: {gerente.CalcularSalarioAnual():C}\n");

        Desarrollador desarrollador = new Desarrollador("Juan Pérez", 202, 35000, "C#");

        desarrollador.MostrarInformacion();
        Console.WriteLine($"Salario Anual: {desarrollador.CalcularSalarioAnual():C}\n");

        Contador contador = new Contador("Ana García", 303, 25000, 40, 50);

        contador.MostrarInformacion();
        Console.WriteLine($"Salario Anual: {contador.CalcularSalarioAnual():C}\n");
    }
}
