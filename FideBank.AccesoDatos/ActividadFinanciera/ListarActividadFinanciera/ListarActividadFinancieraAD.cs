using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ListarActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.ListarActividadFinanciera
{
    public class ListarActividadFinancieraAD : IListarActividadFinancieraAD
    {
        private Contexto _elContexto;

        public ListarActividadFinancieraAD()
        {
            _elContexto = new Contexto();
        }

        public List<ActividadFinancieraDto> Obtener()
        {
            List<ActividadFinancieraDto> laListaDeActividadFin = (from ActividadFinanciera in _elContexto.Actividades_Financiera
                                                 select new ActividadFinancieraDto
                                                 {
                                                     IdActividadFinanciera = ActividadFinanciera.IdActividadFinanciera,
                                                     NombreActividadFinanciera = ActividadFinanciera.NombreActividadFinanciera,
                                                     DescripcionActividadFinanciera = ActividadFinanciera.DescripcionActividadFinanciera,
                                                     NivelDeRiesgo = ActividadFinanciera.NivelDeRiesgo,
                                                     FechaDeRegistro = ActividadFinanciera.FechaDeRegistro,
                                                     FechaDeModificacion = ActividadFinanciera.FechaDeModificacion,
                                                     Estado = ActividadFinanciera.Estado

                                                 }).ToList();
            return laListaDeActividadFin;
        }
    }
}
