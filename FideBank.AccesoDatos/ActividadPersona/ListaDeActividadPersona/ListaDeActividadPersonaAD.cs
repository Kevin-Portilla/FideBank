using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadPersona.ListaActividadesPersona
{
    public class ListaDeActividadPersonaAD : IListaDeActividadPersonaAD
    {
        private Contexto _elContexto;

        public ListaDeActividadPersonaAD()
        {
            _elContexto = new Contexto();
        }

        public List<ActividadPersonaDto> Obtener(int IdPersona)
        {
            List<ActividadPersonaDto> laListaDeActividades = (from ActividadPersona in _elContexto.ActividadesPersona
                                                              join ActividadFinanciera in _elContexto.Actividades_Financiera
                                                              on ActividadPersona.IdActividadFinanciera equals ActividadFinanciera.IdActividadFinanciera
                                                              where ActividadPersona.IdPersona == IdPersona && ActividadPersona.Estado == true
                                                              select new ActividadPersonaDto
                                                                 {
                                                                     IdActividadPersona = ActividadPersona.IdActividadPersona,
                                                                     IdActividadFinanciera = ActividadPersona.IdActividadFinanciera,
                                                                     IdPersona = ActividadPersona.IdPersona,
                                                                     FechaDeRegistro = ActividadPersona.FechaDeRegistro,
                                                                     FechaDeModificacion = ActividadPersona.FechaDeModificacion,
                                                                     Estado = ActividadPersona.Estado,
                                                                     ActividadFinanciera = ActividadFinanciera.NombreActividadFinanciera,
                                                                     NivelDeRiesgo = ActividadFinanciera.NivelDeRiesgo,
                                                                     FechaDeRegistroActividadFinanciera = ActividadFinanciera.FechaDeRegistro
                                                              }).ToList();
            return laListaDeActividades;
        }
    }
}
