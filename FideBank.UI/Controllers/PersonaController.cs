using Fidebank.Abstracciones.LogicaDeNegocio.Persona.AgregarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EditarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EliminarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ListaDePersonas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.LogicaDeNegocio.Persona.AgregarPersona;
using FideBank.LogicaDeNegocio.Persona.EditarPersona;
using FideBank.LogicaDeNegocio.Persona.EliminarPersona;
using FideBank.LogicaDeNegocio.Persona.ListaDePersonas;
using FideBank.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.Controllers
{
    public class PersonaController : Controller
    {
        private readonly IAgregarPersonaLN _agregarPersonaLN;
        private readonly IEditarPersonaLN _editarPersonaLN;
        private readonly IEliminarPersonaLN _eliminarPersonaLN;
        private readonly IObtenerListaDePersonasLN _obtenerListaDePersonasLN;
        private readonly IObtenerPersonaPorIdLN _obtenerPersonaPorIdLN;

        public PersonaController()
        {
            _agregarPersonaLN = new AgregarPersonaLN();
            _editarPersonaLN = new EditarPersonaLN();
            _eliminarPersonaLN = new EliminarPersonaLN();
            _obtenerListaDePersonasLN = new ObtenerLaListaDePersonasLN();
            _obtenerPersonaPorIdLN = new ObtenerPersonaPorIdLN();
        }
        // GET: Persona
        public ActionResult ListaDePersonas()
        {
            List<PersonaDto> laListaDePersona = _obtenerListaDePersonasLN.Obtener();
            return View(laListaDePersona);
        }

        // GET: Persona/Details/5
        public ActionResult Details(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
            return View(laPersonaEnBaseDeDatos);
        }

        // GET: Persona/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Persona/Create
        [HttpPost]
        public async Task<ActionResult> Create(PersonaDto laPersonaParaGuardar)
        {
            try
            {
                int cantidadDeFilasAfectadas = await _agregarPersonaLN.Agregar(laPersonaParaGuardar);
                return RedirectToAction("ListaDePersonas");
            }
            catch
            {
                return View();
            }
        }

        // GET: Persona/Edit/5
        public ActionResult Edit(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
            return View(laPersonaEnBaseDeDatos);
        }

        // POST: Persona/Edit/5
        [HttpPost]
        public ActionResult Edit(int idDeLaPersonaABuscar, PersonaDto laPersonaParaGuardar)
        {
            try
            {
                int cantidadDeFilasAfectadas = _editarPersonaLN.Editar(laPersonaParaGuardar);
                return RedirectToAction("ListaDePersonas");
            }
            catch
            {
                return View();
            }
        }

        // GET: Persona/Delete/5
        public ActionResult Delete(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
            return View(laPersonaEnBaseDeDatos);
        }

        // POST: Persona/Delete/5
        [HttpPost]
        public ActionResult Delete(int idLaPersonaAEliminar, PersonaDto laPersonaParaEliminar)
        {
            try
            {
                int cantidadDeFilasAfectadas = _eliminarPersonaLN.Eliminar(idLaPersonaAEliminar);
                return RedirectToAction("ListaDePersonas");
            }
            catch
            {
                return View();
            }
        }
    }
}
