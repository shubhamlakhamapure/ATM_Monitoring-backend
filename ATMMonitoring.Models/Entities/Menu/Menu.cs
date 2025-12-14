using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ATMMonitoring.Models.Entities.Menu
{
    public class Menu
    {
        [Key]
        public int iMenu { get; set; }

        [Required]
        [StringLength(200)]
        public string MenuName { get; set; }

        public int? ParentMenuId { get; set; }

        [Required]
        [StringLength(100)]
        public string Controller { get; set; }

        [Required]
        [StringLength(100)] // Reduced length for better practicality
        public string ActionName { get; set; }


        public string? Icon { get; set; }

        [Required]
        public int ControllerOrder { get; set; }

        [Required]
        public int ActionOrder { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public bool IsSubMenu { get; set; } = false; // Optional if logic uses ParentMenuId

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public long? UpdatedBy { get; set; }

        // Optional for better audit
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public long? CreatedBy { get; set; }


        public virtual ICollection<Menu> SubMenus { get; set; } = new List<Menu>(); // Initialize to avoid null references
    }

}
