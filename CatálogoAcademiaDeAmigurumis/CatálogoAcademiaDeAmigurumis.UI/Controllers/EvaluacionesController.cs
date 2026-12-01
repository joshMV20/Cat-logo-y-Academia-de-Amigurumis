using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.ActividadEvaluativa;
using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Calificacion;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class EvaluacionesController : Controller
    {
        // GET: Evaluaciones
        public ActionResult Index()
        {
            return RedirectToAction("GestionarActividades");
        }

        // GET: Evaluaciones/ConfigurarPonderaciones 
        public ActionResult ConfigurarPonderaciones(int? idCurso)
        {
            ViewBag.IdCurso = idCurso ?? 1;
            return View();
        }

        // POST: Evaluaciones/ConfigurarPonderaciones
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfigurarPonderaciones(FormCollection collection)
        {
            try
            {
                TempData["MensajePonderacion"] = "Esquema de ponderación guardado (Suma: 100%).";
                return RedirectToAction("GestionarActividades");
            }
            catch
            {
                return View();
            }
        }

        // GET: Evaluaciones/GestionarActividades 
        public ActionResult GestionarActividades()
        {
            var actividades = new List<ActividadEvaluativaDto>()
            {
                new ActividadEvaluativaDto
                {
                    IdActividad = 1,
                    IdCurso = 1,
                    Nombre = "Práctica 1: Anillo Mágico y Esfera Base",
                    Descripcion = "Entrega de esfera tejida en punto bajo con tensión uniforme.",
                    FechaEntrega = new DateTime(2026, 12, 12),
                    PuntajeMaximo = 100,
                    TipoActividad = "Práctica (30%)"
                },
                new ActividadEvaluativaDto
                {
                    IdActividad = 2,
                    IdCurso = 1,
                    Nombre = "Proyecto Final: Osito Kroche Completo",
                    Descripcion = "Ensamblaje de cabeza, cuerpo, extremidades y bordado facial.",
                    FechaEntrega = new DateTime(2026, 12, 20),
                    PuntajeMaximo = 100,
                    TipoActividad = "Proyecto Final (40%)"
                }
            };

            return View(actividades);
        }

        // POST: Evaluaciones/CrearActividad 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearActividad(FormCollection collection)
        {
            try
            {
                // TODO: Guardar nueva actividad evaluativa en BD
                TempData["MensajeEvaluacion"] = "Actividad evaluativa creada correctamente.";
                return RedirectToAction("GestionarActividades");
            }
            catch
            {
                return RedirectToAction("GestionarActividades");
            }
        }

        // GET: Evaluaciones/CalificarActividad/1 
        public ActionResult CalificarActividad(int id)
        {
            ViewBag.IdActividad = id;
            var notas = new List<CalificacionDto>()
            {
                new CalificacionDto { IdCalificacion = 1, IdActividad = id, IdEstudiante = 1, NotaObtenida = 95, Retroalimentacion = "Excelente tensión del hilo y cierre invisible." },
                new CalificacionDto { IdCalificacion = 2, IdActividad = id, IdEstudiante = 2, NotaObtenida = 88, Retroalimentacion = "Muy buen avance, cuidar simetría en disminuciones." }
            };

            return View(notas);
        }

        // POST: Evaluaciones/CalificarActividad/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CalificarActividad(int id, FormCollection collection)
        {
            try
            {
                TempData["MensajeEvaluacion"] = "Calificaciones registradas y promedio recalculado.";
                return RedirectToAction("GestionarActividades");
            }
            catch
            {
                return View();
            }
        }

        // GET: Evaluaciones/MiProgreso 
        public ActionResult MiProgreso()
        {
            var misNotas = new List<CalificacionDto>()
            {
                new CalificacionDto { IdCalificacion = 1, IdActividad = 1, IdEstudiante = 1, NotaObtenida = 95, Retroalimentacion = "Excelente tensión del hilo y cierre invisible." },
                new CalificacionDto { IdCalificacion = 2, IdActividad = 2, IdEstudiante = 1, NotaObtenida = 92, Retroalimentacion = "Acabados limpios y proporciones exactas." }
            };

            return View(misNotas);
        }
    }
}
