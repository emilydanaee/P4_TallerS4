using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace P4_TallerS4.Models
{
    public class Estudiante
    {
        [Key]
        public int idEstudiante { set; get; }
        [Required]
        public string nombreEstudiante { set; get; }
        public string apellidoEstudiante { set; get; }
        public string carreraEstudiante { set; get; }
        public virtual ICollection<Universidad> Universidades { get; set; }
    }
}