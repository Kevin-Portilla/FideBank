using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFiancierasPorPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerActividadesFinancierasDisponibles;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.ActividadPersona.AgregarActividadPersona;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFinancierasPorPersonaLN;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadPersona.ObtenerActividadesFinancieraDisponibles
{
    public class ObtenerActividadesFinancierasDisponiblesLN : IObtenerActividadFinancierasDisponiblesLN
    {
        private IListaIdActividadesFinancierasPorPersonaLN _listaIdActividadesFinancierasPorPersonaLN;
        private IListarActividadFinancieraLN _listaActividadesFinancierasLN;

        public ObtenerActividadesFinancierasDisponiblesLN()
        {
            _listaIdActividadesFinancierasPorPersonaLN = new ListaIdActividadesFinancierasPorPersonaLN();
            _listaActividadesFinancierasLN = new ListarActividadFinancieraLN();
        }

        public List<ActividadFinancieraDto> ObtenerActividadesFinancierasDisponibles(int IdPersona)
        {
            List<ActividadFinancieraDto> laListaDeActividadesFinancieras = _listaActividadesFinancierasLN.Obtener();

            List<int> listaDeActividadesRegistradasEnPersona = _listaIdActividadesFinancierasPorPersonaLN.ObtenerIdsActividadesPorPersona(IdPersona);

            List<ActividadFinancieraDto> actividadesDisponibles = laListaDeActividadesFinancieras
                .Where(a => !listaDeActividadesRegistradasEnPersona.Contains(a.IdActividadFinanciera))
                .ToList();

            return actividadesDisponibles;
        }
    }
}
