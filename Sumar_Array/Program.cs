/*
Sumar elementos de un array crear un programa que: 
- Pida al usuario cuántos números va a ingresar 
- Guarde los números en un array Muestre la suma total 
💡 Pistas: 
- Usa int[] 
- Usa un for 
*/
namespace Sumar_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cuántos números va a ingresar?"); 
            int n = int.Parse(Console.ReadLine()); 

            int[] numeros = new int[n]; 

            int suma = 0; 

            for (int i = 0; i < n; i++) 
            { 
                Console.WriteLine("Ingresa un número para el array: "); 
                numeros[i] = int.Parse(Console.ReadLine()); 

                suma += numeros[i]; 
            }

            Console.WriteLine("La suma total de los elementos del array es: " + suma);

        }
    }
}
