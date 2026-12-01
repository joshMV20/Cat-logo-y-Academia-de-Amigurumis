using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.MaterialEducativo;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class MaterialesController : Controller
    {
        public ActionResult Index()
        {
            return RedirectToAction("ConsultarMateriales");
        }

        // GET: Materiales/GestionarMateriales 
        public ActionResult GestionarMateriales()
        {
            var lista = new List<MaterialEducativoDto>()
            {
                new MaterialEducativoDto
                {
                    IdMaterial = 1,
                    IdCurso = 1,
                    Nombre = "Patrón Oficial: Osito Kroche Base (PDF)",
                    Tipo = "PDF",
                    RutaArchivo = "~/Materiales/Patron_Osito_Kroche.pdf",
                    Estado = "Publicado"
                },
                new MaterialEducativoDto
                {
                    IdMaterial = 2,
                    IdCurso = 1,
                    Nombre = "Video Tutorial: Anillo Mágico y Cierre Invisible",
                    Tipo = "Enlace Externo",
                    UrlExterna = "https://www.youtube.com",
                    Estado = "Publicado"
                }
            };

            return View(lista);
        }

        // POST: Materiales/SubirMaterial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubirMaterial(FormCollection collection)
        {
            try
            {
                // TODO: Validar PDF/JPG/PNG (máx 10 MB) o enlace externo y guardar 
                TempData["MensajeMaterial"] = "Material educativo publicado correctamente para el curso.";
                return RedirectToAction("GestionarMateriales");
            }
            catch
            {
                return RedirectToAction("GestionarMateriales");
            }
        }

        // GET: Materiales/ConsultarMateriales 
        public ActionResult ConsultarMateriales()
        {
            var lista = new List<MaterialEducativoDto>()
            {
                new MaterialEducativoDto
                {
                    IdMaterial = 1,
                    IdCurso = 1,
                    Nombre = "Patrón Oficial: Osito Kroche Base (PDF)",
                    Tipo = "PDF",
                    RutaArchivo = "~/Materiales/Patron_Osito_Kroche.pdf",
                    Estado = "Publicado"
                },
                new MaterialEducativoDto
                {
                    IdMaterial = 2,
                    IdCurso = 1,
                    Nombre = "Diagrama de Puntos Básicos de Crochet",
                    Tipo = "Imagen",
                    RutaArchivo = "~/Imagenes/OsoKroche.png",
                    Estado = "Publicado"
                },
                new MaterialEducativoDto
                {
                    IdMaterial = 3,
                    IdCurso = 1,
                    Nombre = "Video Tutorial: Anillo Mágico Paso a Paso",
                    Tipo = "Enlace Externo",
                    UrlExterna = "https://www.youtube.com",
                    Estado = "Publicado"
                }
            };

            return View(lista);
        }
    }
}