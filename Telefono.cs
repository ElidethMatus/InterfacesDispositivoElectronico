using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DE;

namespace Dispositivos
{ 
    public class Telefono : IDispositivoElectronico
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; set; }

        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine($"El teléfono {Marca} {Modelo} ha sido encendido.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine($"El teléfono {Marca} {Modelo} ha sido apagado.");
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendido" : "Apagado";
            Console.WriteLine($"Teléfono: {Marca} {Modelo} - Estado: {estado}");
        }
    }
}