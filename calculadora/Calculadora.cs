namespace OperadorMatematico
{
public class Calculadora
{

    private double memoria;

    public double Memoria { get => memoria; }
    public void Sumar(double termino)
    {
        memoria += termino;
    }

    public void Restar(double termino)
    {
        memoria -= termino;
    }

    public void Multiplicar(double termino)
    {
        memoria *= termino;
    }

    public void Dividir(double termino)
    {
        if (termino != 0)
        {
            memoria /= termino;
        }
        else
        {
            Console.WriteLine("Error: No se puede dividir por cero.");
        }
    }

      public void Limpiar()
    {
        memoria = 0;
    }

    
}

}