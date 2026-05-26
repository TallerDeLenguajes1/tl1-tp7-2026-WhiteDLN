namespace Sistema{
enum DiaDeLaSemana : int
{
    Lunes = 1,
    Martes = 2,
    Miercoles = 3,
    Jueves = 4,
    Viernes = 5,
    Sabado = 6,
    Domingo = 7
}

enum Cargo : int
{
    Auxiliar = 1,
    Administrativo = 2,
    Ingeniero = 3,

    Especialista = 4,

    Investigador = 5
}

public class Empleado
{
    private string nombre;

    private string apellido;

    private DateTime fechaNacimiento;

    private DateTime fechaIngreso;

    private char EstadoCivil;

    private double sueldo;  

    private Cargo cargo;

    public string Nombre { get => nombre; set => nombre = value; }

    public string Apellido { get => apellido; set => apellido = value; }

    public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }

    public DateTime FechaIngreso { get => fechaIngreso; set => fechaIngreso = value; }

    public char EstadoCivil1 { get => EstadoCivil; set => EstadoCivil = value; }

    public double Sueldo { get => sueldo; set => sueldo = value; }

    internal Cargo Cargo { get => cargo; set => cargo = value; }


    public int Antiguedad()
    {
        return DateTime.Now.Year - fechaIngreso.Year;
    }
}

}