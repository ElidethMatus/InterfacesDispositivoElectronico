using System;
using Computadora;
using Dispositivos;

namespace InterfacesDispositivosElectronico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear un teléfono y una laptop con datos precargados
            Telefono telefono = new Telefono
            {
                Marca = "Samsung",
                Modelo = "Galaxy S23",
                EstaEncendido = false
            };

            Laptop laptop = new Laptop
            {
                Marca = "Dell",
                Modelo = "XPS 15",
                EstaEncendido = false,
                NivelBateria = 85
            };

            // Estado inicial
            Console.WriteLine("Estado inicial:");
            telefono.MostrarEstado();
            laptop.MostrarEstado();
            Console.WriteLine();

            // Encender dispositivos
            Console.WriteLine("Encendiendo dispositivos...");
            telefono.Encender();
            laptop.Encender();
            Console.WriteLine();

            // Estado después de encender
            Console.WriteLine("Estado después de encender:");
            telefono.MostrarEstado();
            laptop.MostrarEstado();
            Console.WriteLine();

            // Apagar dispositivos
            Console.WriteLine("Apagando dispositivos...");
            telefono.Apagar();
            laptop.Apagar();
            Console.WriteLine();

            // Estado final
            Console.WriteLine("Estado final:");
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.ReadKey();
        }
    }
}