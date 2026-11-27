using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KooliProjekt.Application.Data
{
    public class user
    {
        public int id { get; set; }

		[Required]
		[StringLength(25)]
		public string name { get; set; }

		[Required]
        [StringLength(100)]
        public string password { get; set; }
        [Required]
        public bool IsAdmin { get; set; }

        [Required]
        [StringLength(100)]
        public string email { get; set; }
    }
}
