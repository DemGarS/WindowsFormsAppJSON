using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WindowsFormsAppJSON.DBCon
{
    [Table("User")]
    public class User
    {
        [Key]
        public int ID { get; set; }

        [StringLength(50)]
        public string SurName { get; set; }

        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string Patronymic { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public int? GenderID { get; set; }

        // Для красивого вывода в ComboBox
        [NotMapped]
        public string FIO => $"{SurName} {FirstName} {Patronymic}".Trim();

        public virtual ICollection<Activity> Activity { get; set; } = new HashSet<Activity>();
    }
}
