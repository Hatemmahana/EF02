using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF02.Database.Models
{
    internal class Course
    {
        public int Id { get; set; }
        [Required]
        [MinLength(1)]
        public int Duration { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name {  get; set; }
        [MaxLength(255)]
        public string Description { get; set; }


    }
}
