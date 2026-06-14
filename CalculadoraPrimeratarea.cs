using System;

class Program
{
static void Main()
{
int opcion = 0;

 while (opcion != 6)
   {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Verificar estudiante");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

 if (!int.TryParse(Console.ReadLine(), out opcion))
  {
  Console.WriteLine("Opción inválida.");
  continue;
  }

 if (opcion >= 1 && opcion <= 4)
  {
    Console.Write("Ingrese el primer número: ");
    double num1 = Convert.ToDouble(Console.ReadLine());

    Console.Write("Ingrese el segundo número: ");
    double num2 = Convert.ToDouble(Console.ReadLine());

    switch (opcion)
    {
    case 1:
    Console.WriteLine("Resultado: " + (num1 + num2));
    break;
       case 2:
           Console.WriteLine("Resultado: " + (num1 - num2));
           break;
       case 3:
           Console.WriteLine("Resultado: " + (num1 * num2));
           break;
       case 4:
           if (num2 != 0)
          Console.WriteLine("Resultado: " + (num1 / num2));
    else
    Console.WriteLine("No se puede dividir entre cero.");
    break;
       }
     }
    else if (opcion == 5)
     {
     Console.Write("Ingrese la nota del estudiante: ");
     double nota = Convert.ToDouble(Console.ReadLine());

     if (nota >= 70)
        Console.WriteLine("Aprobado");
    else
        Console.WriteLine("Reprobado");
      }
    else if (opcion != 6)
     {
     Console.WriteLine("Opción no válida.");
     }
     }

     Console.WriteLine("Programa finalizado.");
    }
}
