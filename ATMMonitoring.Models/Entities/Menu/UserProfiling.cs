using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ATMMonitoring.Models.Entities.Menu
{
    public class UserProfiling
    {
        [Key]
        public int iUserProfile { get; set; }


        [Required]
        public int iRole { get; set; }

        [Required]
        public bool CreateProfile { get; set; }

        [Required]
        public bool ReadProfile { get; set; }

        [Required]
        public bool EditProfile { get; set; }

        [Required]
        public bool DeleteProfile { get; set; }

        [Required]
        public bool Menuview { get; set; }

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [Required]
        public long UpdatedBy { get; set; }

        // Navigation property
        public Menu Menu { get; set; }

        [Required]
        public int iMenu { get; set; }
    }
}
