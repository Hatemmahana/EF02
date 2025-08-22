using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF02.Database.Models
{
    internal class Student
    {
        public int Id { get; set; }
        [MaxLength(50,ErrorMessage ="invalid")]
        [Required]
       public string Fname { get; set; }
        [MaxLength(50, ErrorMessage = "invalid")]
        [Required]
        public string Lname { get; set; }
        [MaxLength(150, ErrorMessage = "invalid")]
        public string Address { get; set; }
        [Range(18,60)]
        public int Age { get; set; }


    }
}
