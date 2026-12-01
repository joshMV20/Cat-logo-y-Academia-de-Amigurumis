using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Asistencia;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class AsistenciasController : Controller
    {
        // GET: Asistencias
        public ActionResult Index()
        {
            return RedirectToAction("RegistrarAsistencia");
        }

        // GET: Asistencias/RegistrarAsistencia 
        public ActionResult RegistrarAsistencia(int? idCurso)
        {
            ViewBag.IdCurso = idCurso ?? 1;
            ViewBag.FechaSeleccionada = DateTime.Today.ToString("yyyy-MM-dd");

            var planilla = new List<AsistenciaDto>()
            {
                new AsistenciaDto
                {
                    IdAsistencia = 1,
                    IdCurso = idCurso ?? 1,
                    IdEstudiante = 1,
                    FechaLeccion = DateTime.Today,
                    Estado = "Presente"
                },
                new AsistenciaDto
                {
                    IdAsistencia = 2,
                    IdCurso = idCurso ?? 1,
                    IdEstudiante = 2,
                    FechaLeccion = DateTime.Today,
                    Estado = "Ausente"
                },
                new AsistenciaDto
                {
                    IdAsistencia = 3,
                    IdCurso = idCurso ?? 1,
                    IdEstudiante = 3,
                    FechaLeccion = DateTime.Today,
                    Estado = "Justificado"
                }
            };

            return View(planilla);
        }

        // POST: Asistencias/RegistrarAsistencia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarAsistencia(FormCollection collection)
        {
            try
            {
                // TODO: Guardar asistencia por lección y registrar cambio en Bitácora si es edición posterior
                TempData["MensajeAsistencia"] = "Planilla de asistencia guardada correctamente.";
                return RedirectToAction("RegistrarAsistencia");
            }
            catch
            {
                return View();
            }
        }

        // GET: Asistencias/HistorialAsistencia 
        public ActionResult HistorialAsistencia()
        {
            var historial = new List<AsistenciaDto>()
            {
                new AsistenciaDto { IdAsistencia = 10, IdCurso = 1, IdEstudiante = 1, FechaLeccion = new DateTime(2026, 11, 7), Estado = "Presente" },
                new AsistenciaDto { IdAsistencia = 11, IdCurso = 1, IdEstudiante = 1, FechaLeccion = new DateTime(2026, 11, 14), Estado = "Presente" },
                new AsistenciaDto { IdAsistencia = 12, IdCurso = 1, IdEstudiante = 1, FechaLeccion = new DateTime(2026, 11, 21), Estado = "Justificado" },
                new AsistenciaDto { IdAsistencia = 13, IdCurso = 1, IdEstudiante = 1, FechaLeccion = new DateTime(2026, 11, 28), Estado = "Ausente" }
            };

            return View(historial);
        }
    }
}
