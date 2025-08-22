using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF02.Database.Models
{
    internal class Topic
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

    }
}
