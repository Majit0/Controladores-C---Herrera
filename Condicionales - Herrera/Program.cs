internal class Program
{
    private static void Main(string[] args)
    {

        Console.WriteLine("ejercicio 1");

        int num1;
        int num2;
        int sum;
        int resta;
        int prod;
        int div;

        Console.WriteLine("Ingrese dos numeros");
        num1 = Convert.ToInt32(Console.ReadLine());
        num2 = Convert.ToInt32(Console.ReadLine());

        if (num1 > num2)
        {
            sum = num1 + num2;
            resta = num1 - num2;

            Console.WriteLine("La suma es: " + sum);
            Console.WriteLine("La diferencia es: " + resta);
        }
        else
        {

            prod = num1 * num2;
            Console.WriteLine("El producto es: " + prod);
            if (num2 != 0)
            {

                div = num1 / num2;
                Console.WriteLine("La division es: " + div);
            }
            else
            {

                Console.WriteLine("Error: no se puede dividir entre 0");

            }

        }

        Console.WriteLine("Ejercicio 2");

        int nota1;
        int nota2;
        int nota3;
        int prom;

        Console.WriteLine("Ingrese tres notas");
        nota1 = Convert.ToInt32(Console.ReadLine());
        nota2 = Convert.ToInt32(Console.ReadLine());
        nota3 = Convert.ToInt32(Console.ReadLine());

        prom = (nota1 + nota2 + nota3) / 3;

        if (prom >= 7)
        {

            Console.WriteLine("Promocionado");

        }
        else
        {

            Console.WriteLine("Reprobado");

        }

        Console.WriteLine("Ejercicio 3");

        int num;
        Console.WriteLine("Ingrese un numero entre 1 y 99");

        num = Convert.ToInt32(Console.ReadLine());

        if (num >= 1 && num <= 9)
        {
            Console.WriteLine("El numero tiene un digito");
        }
        else if (num >= 10 && num <= 99)
        {
            Console.WriteLine("El numero tiene dos digitos");
        }
        else
        {
            Console.WriteLine("Error: el numero debe estar entre 1 y 99");
        }

    }
}