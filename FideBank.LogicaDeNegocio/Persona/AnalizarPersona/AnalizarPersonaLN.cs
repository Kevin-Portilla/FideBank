using Fidebank.Abstracciones.AccesoADatos.AnalizarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.AnalizarPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Persona.AnalizarPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.AnalizarPersona
{
    public class AnalizarPersonaLN : IAnalizarPersonaLN
    {
        private IAnalizarPersonaAD _AnalizarPersonaAD;

        public AnalizarPersonaLN()
        {
            _AnalizarPersonaAD = new AnalizarPersonaAD();
        }

        public AnalisisPersonaDto Analizar(PersonaDto persona, List<ArchivoAnalisisDto> archivosAnalisis, List<PalabrasClavesDto> listaPalabrasClave, List<ActividadFinancieraDto> listaActividadPersona)
        {
            AnalisisPersonaDto elAnalisisPersona = _AnalizarPersonaAD.Analizar(persona, archivosAnalisis, listaPalabrasClave, listaActividadPersona);
            return elAnalisisPersona;
        }
    }
}
