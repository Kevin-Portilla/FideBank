using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorIdentificacion
{
    public interface IObtenerPersonaPorIdentificacionAD
    {
        bool Obtener(string identificacionDeLaPersonaABuscar);
    }
}
