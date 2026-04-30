using System;

class Program
{
    static void Main()
    {
        string nombre = "Agustin";
        int edad = 18;
        double altura = 1.75;
        string ciudad = "Buenos Aires";

        var numero = 10;
        var texto = "Hola";
        var decimalNum = 3.14;

        Console.WriteLine(numero.GetType());
        Console.WriteLine(texto.GetType());
        Console.WriteLine(decimalNum.GetType());

        bool esMayorDeEdad = edad >= 18;

        char inicial = 'A';

        Console.WriteLine("Nombre: " + nombre);
        Console.WriteLine("Edad: " + edad);
        Console.WriteLine("Altura: " + altura);
        Console.WriteLine("Ciudad: " + ciudad);
        Console.WriteLine("Es mayor de edad: " + esMayorDeEdad);
        Console.WriteLine("Inicial: " + inicial);

        Console.WriteLine($"Hola, soy {nombre}, tengo {edad} años y vivo en {ciudad}");
    }
}
//7. Error: No se puede convertir implícitamente el tipo 'string' en 'int'
//8. Error: Uso de variable local no asignada 'numeroSinValor'