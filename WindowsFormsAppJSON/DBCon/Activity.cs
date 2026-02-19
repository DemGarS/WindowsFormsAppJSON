using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WindowsFormsAppJSON.DBCon
{
    [Table("Activity")]
    public class Activity
    {
        [Key]
        public int ID { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public int Day { get; set; }

        // В методичке Time — тип time в SQL, удобно хранить как TimeSpan
        public TimeSpan Time { get; set; }

        // FK -> Event
        public int EventPlanID { get; set; }
        public virtual Event EventPlan { get; set; }

        // FK -> User (модератор)
        public int ModeratorID { get; set; }
        public virtual User User { get; set; }

        // JSON со списком ID жюри (List<int>)
        [Required]
        public string GroupsJury { get; set; }
    }
}
