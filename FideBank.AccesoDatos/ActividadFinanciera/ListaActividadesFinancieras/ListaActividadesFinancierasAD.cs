using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.ListaActividadesFinancieras
{
    public class ListaActividadesFinancierasAD : IListaActividadesFinancierasAD
    {
        private Contexto _elContexto;

        public ListaActividadesFinancierasAD()
        {
            _elContexto = new Contexto();
        }

        public List<ActividadFinancieraDto> Obtener()
        {
            List<ActividadFinancieraDto> laListaDeActividades = (from Actividades in _elContexto.ActividadFinanciera
                                                              select new ActividadFinancieraDto
                                                              {
                                                                  IdActividadFinanciera = Actividades.IdActividadFinanciera,
                                                                  NombreActividadFinanciera = Actividades.NombreActividadFinanciera,
                                                                  DescripcionActividadFinanciera = Actividades.DescripcionActividadFinanciera,
                                                                  NivelDeRiesgo = Actividades.NivelDeRiesgo,
                                                                  FechaDeRegistro = Actividades.FechaDeRegistro,
                                                                  FechaDeModificacion = Actividades.FechaDeModificacion,
                                                                  Estado = Actividades.Estado
                                                              }).ToList();
            return laListaDeActividades;
        }
    }
}
