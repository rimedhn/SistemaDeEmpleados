
public class Contador : Empleado
{
    public int HorasExtras { get; set; }
    public double PagoPorHoraExtra { get; set; }

    public Contador(string nombre, int id, double salarioBase, int horasExtras, double pagoPorHoraExtra)
        : base(nombre, id, salarioBase)
    {
        HorasExtras = horasExtras;
        PagoPorHoraExtra = pagoPorHoraExtra;
    }

    public override double CalcularSalarioAnual()
    {
        double pagoTotalHorasExtras = HorasExtras * PagoPorHoraExtra;
        return (SalarioBase * 12) + pagoTotalHorasExtras;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"--- Información del Contador ---");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Salario Base: {SalarioBase:C}");
        Console.WriteLine($"Horas Extras: {HorasExtras}");
        Console.WriteLine($"Pago por Hora Extra: {PagoPorHoraExtra:C}");
    }
}
