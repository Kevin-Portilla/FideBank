using Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.ListarAnalisisPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.ObtenerAnalisisPorPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using FideBank.LogicaDeNegocio.AnalisisPersona.ListarAnalisisPersona;
using FideBank.LogicaDeNegocio.AnalisisPersona.ObtenerAnalisisPorPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.Controllers
{
    [Authorize]
    public class AnalisisPersonaController : Controller
    {
        private readonly IListarAnalisisPersonaLN _ListarAnalisisPersonaLN;
        private readonly IObtenerAnalisisPorPersonaLN _ObtenerAnalisisPorPersonaLN;


        public AnalisisPersonaController()
        {
            _ListarAnalisisPersonaLN = new ListarAnalisisPersonaLN();
            _ObtenerAnalisisPorPersonaLN = new ObtenerAnalisisPorPersonaLN();
        }
        // GET: AnalisisPersona
        public ActionResult ListaAnalisisPersona()
        {
            List<AnalisisPersonaDto> laListaDeAnalisisPersona = _ListarAnalisisPersonaLN.Obtener();
            return View(laListaDeAnalisisPersona); ;
        }

        public ActionResult ListaAnalisisPersonaPorPersona(int idDelPersonaABuscar)
        {
            List<AnalisisPersonaDto> laListaDeAnalisisPersona = _ObtenerAnalisisPorPersonaLN.Obtener(idDelPersonaABuscar);
            return View(laListaDeAnalisisPersona);
        }

        // GET: AnalisisPersona/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AnalisisPersona/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AnalisisPersona/Create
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

        // GET: AnalisisPersona/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AnalisisPersona/Edit/5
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

        // GET: AnalisisPersona/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AnalisisPersona/Delete/5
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
