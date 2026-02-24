using ENTIDADES;
using LOGICA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LOGICA;
namespace Presentacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Raza r1 = new Raza(1, "Drakorian");
            Raza r2 = new Raza(2, "Sylfari");
            Raza r3 = new Raza(3, "Lumorian");
            Raza r4 = new Raza(4, "Varkun");
            Raza r5 = new Raza(5, "Aetheryn");

            ServicioRaza servicio = new ServicioRaza();


            Console.WriteLine(servicio.Guardar(r1));
            Console.WriteLine(servicio.Guardar(r2));
            Console.WriteLine(servicio.Guardar(r3));
            Console.WriteLine(servicio.Guardar(r4));
            Console.WriteLine(servicio.Guardar(r5));


            //servicio.Guardar(r2);
            //servicio.Guardar(r3);
            //servicio.Guardar(r4);
            //servicio.Guardar(r5);

            var lista = servicio.Consultar();
            Console.WriteLine();

            Console.WriteLine("id        nombre");

            Console.WriteLine("----------------------------------");
            foreach (var item in lista)
            {
                Console.WriteLine($"{item.Id}       {item.Nombre}");
                Console.WriteLine("----------------------------------");
            }

            Console.ReadKey();
        }
    }
}
