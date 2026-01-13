using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.AnalizarPersona
{
    public interface IAnalizarPersonaAD
    {
        AnalisisPersonaDto Analizar(PersonaDto persona, List<ArchivoAnalisisDto> archivosAnalisis, List<PalabrasClavesDto> listaPalabrasClave, List<ActividadFinancieraDto> listaActividadPersona);
    }
}
