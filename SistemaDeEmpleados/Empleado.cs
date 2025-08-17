

public abstract class Empleado
{
    // Propiedades comunes a todos los empleados
    public string Nombre { get; set; }
    public int ID { get; set; }
    public double SalarioBase { get; set; }

    // Constructor para inicializar las propiedades
    public Empleado(string nombre, int id, double salarioBase)
    {
        Nombre = nombre;
        ID = id;
        SalarioBase = salarioBase;
    }

    // Métodos abstractos que las clases hijas deben implementar
    public abstract double CalcularSalarioAnual();
    public abstract void MostrarInformacion();
}
