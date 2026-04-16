using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Web;

namespace P4_TallerS4.Models
{
    public class Universidad
    {
        [Key]
        public int idUniversidad { get; set; }
        [Required]
        public string nombreUniversidad { get; set; }
        public string tipoUniversidad { get; set; }
        public virtual ICollection<Estudiante> Estudiantes { get; set; }
    }
}