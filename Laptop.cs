using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DE;

namespace Computadora
{
    public class Laptop : IDispositivoElectronico
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; set; }
        public int NivelBateria { get; set; }

        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine($"La laptop {Marca} {Modelo} ha sido encendida.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine($"La laptop {Marca} {Modelo} ha sido apagada.");
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendida" : "Apagada";
            Console.WriteLine($"Laptop: {Marca} {Modelo} - Estado: {estado} - Batería: {NivelBateria}%");
        }
    }
}
