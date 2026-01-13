using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorIdentificacion
{
    public interface IObtenerPersonaPorIdentificacionLN
    {
        bool Obtener(string identificacionDeLaPersonaABuscar);
    }
}
