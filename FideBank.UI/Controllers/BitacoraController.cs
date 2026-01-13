using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.ListadoBitacora;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.AgregarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EditarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EliminarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ListaDePersonas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.LogicaDeNegocio.Bitacora.ListadoBitacora;
using FideBank.LogicaDeNegocio.Persona.AgregarPersona;
using FideBank.LogicaDeNegocio.Persona.EditarPersona;
using FideBank.LogicaDeNegocio.Persona.EliminarPersona;
using FideBank.LogicaDeNegocio.Persona.ListaDePersonas;
using FideBank.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class BitacoraController : Controller
    {
        private readonly IListadoBitacoraLN _ObtenerListadoBitacoraLN;

        public BitacoraController()
        {
            _ObtenerListadoBitacoraLN = new ListadoBitacoraLN();
        }
        // GET: Bitacora
        public ActionResult ListadoBitacora()
        {
            List<BitacoraDto> laListaDeBitacora = _ObtenerListadoBitacoraLN.Obtener();
            return View(laListaDeBitacora);
        }

        // GET: Bitacora/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Bitacora/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Bitacora/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Bitacora/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Bitacora/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Bitacora/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Bitacora/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
