using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Inscripcion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class InscripcionController : Controller
    {
        // GET: Inscripcion
        public ActionResult MisSolicitudes()
        {
            var lista = new List<InscripcionACursoDto>()
    {
        new InscripcionACursoDto()
        {
            IdCurso = 1,
            IdEstudiante = 1,
            NombreCompleto = "Joshua Molina",
            CorreoElectronico = "joshua@gmail.com",
            Telefono = "8888-8888",
            FechaSolicitud = DateTime.Today,
            Estado = "Pendiente"
        },

        new InscripcionACursoDto()
        {
            IdCurso = 2,
            IdEstudiante = 1,
            NombreCompleto = "Joshua Molina",
            CorreoElectronico = "joshua@gmail.com",
            Telefono = "8888-8888",
            FechaSolicitud = DateTime.Today.AddDays(-3),
            Estado = "Aprobada"
        }
    };

            return View(lista);
        }

        // GET: Inscripcion/Details/5
        public ActionResult DetalleSolicitud(int id)
        {
            var solicitud = new InscripcionACursoDto
            {
                IdCurso = 1,
                IdEstudiante = id,
                NombreCompleto = "María González",
                CorreoElectronico = "maria@email.com",
                Telefono = "8888-8888",
                FechaSolicitud = DateTime.Now,
                Estado = "Pendiente"
            };

            return View(solicitud);
        }
        // GET: Inscripcion/Create
        public ActionResult RegistrarInscripcion(int idCurso)
        {
            var modelo = new InscripcionACursoDto()
            {
                IdCurso = idCurso,

                FechaSolicitud = DateTime.Now,

                Estado = "Pendiente de aprobación"
            };

            return View(modelo);
        }

        // POST: Inscripcion/Create
        [HttpPost]
        public ActionResult RegistrarInscripcion(FormCollection collection)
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

        //// GET: Inscripcion/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: Inscripcion/Edit/5
        //[HttpPost]
        //public ActionResult Edit(int id, FormCollection collection)
        //{
        //    try
        //    {
        //        // TODO: Add update logic here

        //        return RedirectToAction("Index");
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // GET: Inscripcion/Delete/5
        public ActionResult CancelarSolicitud(int id)
        {
            var solicitud = new InscripcionACursoDto
            {
                IdCurso = 1,
                IdEstudiante = id,
                NombreCompleto = "María González",
                CorreoElectronico = "maria@email.com",
                Telefono = "8888-8888",
                FechaSolicitud = DateTime.Now.AddDays(-3),
                Estado = "Pendiente"
            };

            return View(solicitud);
        }
        // POST: Inscripcion/Delete/5
        [HttpPost]
        public ActionResult CancelarSolicitud(int id, FormCollection collection)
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
