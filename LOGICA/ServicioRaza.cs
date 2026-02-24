using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTIDADES;

namespace LOGICA
{
    public class ServicioRaza
    {
        List<Raza> listaRazas = new List<Raza>();

        public string Guardar(Raza raza)
        {
            //validar
            if (raza == null)
            {
                return ("la raza no ouede ser nula ");
            }
            listaRazas.Add(raza);
            return $"se guardo la raza {raza.Nombre} ....";
        }
        
        public List<Raza> Consultar()
        {
            return listaRazas;
        }
    }
}
