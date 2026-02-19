using System.Data.Entity;

namespace WindowsFormsAppJSON.DBCon
{
    // Название контекста — Model1, как в методичке
    public class Model1 : DbContext
    {
        public Model1() : base("name=Model1")
        {
        }

        public DbSet<Activity> Activity { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Event> Event { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Явно задаём связи, чтобы совпадало с полями EventPlanID и ModeratorID
            modelBuilder.Entity<Activity>()
                .HasRequired(a => a.EventPlan)
                .WithMany(e => e.Activity)
                .HasForeignKey(a => a.EventPlanID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Activity>()
                .HasRequired(a => a.User)
                .WithMany(u => u.Activity)
                .HasForeignKey(a => a.ModeratorID)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
