using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WindowsFormsAppJSON.DBCon
{
    [Table("Event")]
    public class Event
    {
        [Key]
        public int ID { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public virtual ICollection<Activity> Activity { get; set; } = new HashSet<Activity>();
    }
}
