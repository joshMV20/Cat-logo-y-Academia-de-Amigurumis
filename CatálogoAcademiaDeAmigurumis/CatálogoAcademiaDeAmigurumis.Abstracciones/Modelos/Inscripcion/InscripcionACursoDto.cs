using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Inscripcion
{
    public class InscripcionACursoDto
    {
        public int IdCurso { get; set; }

        public int IdEstudiante { get; set; }

        public string NombreCompleto { get; set; }

        public string CorreoElectronico { get; set; }

        public string Telefono { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public string Estado { get; set; }
    }
}
