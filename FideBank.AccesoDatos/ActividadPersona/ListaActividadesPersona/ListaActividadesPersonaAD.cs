using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadPersona.ListaActividadesPersona
{
    public class ListaActividadesPersonaAD : IListaActividadesPersonaAD
    {
        private Contexto _elContexto;

        public ListaActividadesPersonaAD()
        {
            _elContexto = new Contexto();
        }

        public List<ActividadPersonaDto> Obtener(int IdPersona)
        {
            List<ActividadPersonaDto> laListaDeActividades = (from Actividades in _elContexto.ActividadPersona
                                                              where Actividades.IdPersona == IdPersona
                                                              select new ActividadPersonaDto
                                                                 {
                                                                     IdActividadPersona = Actividades.IdActividadPersona,
                                                                     IdActividadFinanciera = Actividades.IdActividadFinanciera,
                                                                     IdPersona = Actividades.IdPersona,
                                                                     FechaDeRegistro = Actividades.FechaDeRegistro,
                                                                     FechaDeModificacion = Actividades.FechaDeModificacion,
                                                                     Estado = Actividades.Estado
                                                                 }).ToList();
            return laListaDeActividades;
        }
    }
}
