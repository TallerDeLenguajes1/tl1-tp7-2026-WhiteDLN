using OperadorMatematico; //PARA MEJORAR LA ORGANIZACIÓN DEL CÓDIGOS, SE HA CREADO UN NAMESPACE PARA LA CLASE CALCULADORA, POR LO QUE SE DEBE IMPORTAR AQUÍ PARA PODER UTILIZARLA.
Calculadora miCalculadora = new Calculadora();


int opcion;
do
{
    Console.WriteLine("Ingrese una operación (sumar[1], restar[2], multiplicar[3], dividir[4]) o 'salir[0]' para terminar:");
    if (int.TryParse(Console.ReadLine(), out opcion))
    {
        if (opcion == 0)
        {
            Console.WriteLine("Saliendo del programa.");
            break;
        }

        Console.WriteLine("Ingrese el término:");
        if (double.TryParse(Console.ReadLine(), out double termino))
        {
            switch (opcion)
            {
                case 1:
                    miCalculadora.Sumar(termino);
                    break;
                case 2:
                    miCalculadora.Restar(termino);
                    break;
                case 3:
                    miCalculadora.Multiplicar(termino);
                    break;
                case 4:
                    miCalculadora.Dividir(termino);
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
            Console.WriteLine($"La memoria de la calculadora es: {miCalculadora.Memoria}"); //MEMORIA ES RESULTADO
        }
        else
        {
            Console.WriteLine("Entrada no válida para el término.");
        }
    }
    else
    {
        Console.WriteLine("Entrada no válida para la opción.");
    }
}
while(opcion != 0);