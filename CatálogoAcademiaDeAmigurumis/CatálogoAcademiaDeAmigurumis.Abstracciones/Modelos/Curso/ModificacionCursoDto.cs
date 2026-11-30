using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Curso
{
    public class ModificacionCursoDTO
    {
        public int IdCurso { get; set; }

        public DateTime FechaAnterior { get; set; }
        public DateTime FechaNueva { get; set; }

        public string ModalidadAnterior { get; set; }
        public string ModalidadNueva { get; set; }

        public string HorarioAnterior { get; set; }
        public string HorarioNuevo { get; set; }

        public int CantidadInscritos { get; set; }
    }
}
