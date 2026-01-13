using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos
{
    public class Contexto : DbContext
    {
        public Contexto()
        {
            Database.SetInitializer<Contexto>(null);
        }

        public DbSet<ActividadPersonaAD> ActividadesPersona { get; set; }
        public DbSet<PersonaAD> Persona { get; set; }

        public DbSet<ArchivoAnalisisAD> ArchivosDeAnalisi { get; set; }

        public DbSet<ActividadFinancieraAD> Actividades_Financiera { get; set; }

        public DbSet<BitacoraAD> Bitacoras { get; set; }
        public DbSet<PalabrasClavesAD> PalabrasClave { get; set; }
        public DbSet<AnalisisPersonaAD> AnalisisPersonas { get; set; }
    }
}
