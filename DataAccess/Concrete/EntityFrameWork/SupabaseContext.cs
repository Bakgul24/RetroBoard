using Microsoft.EntityFrameworkCore;
using Entity.Concrete;

namespace DataAccess.Concrete.EntityFrameWork
{
    public class SupabaseContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=aws-1-eu-west-2.pooler.supabase.com;Port=6543;Database=postgres;Username=postgres.gdvhitzjbqhluycsozpx;Password=Rgaytk1907.;SSL Mode=Require;Trust Server Certificate=true"
                );
            }
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Retro> Retros { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<RetroCategory> RetroCategories { get; set; }
        public DbSet<RetroSetting> RetroSettings { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Comment> Comments { get; set; }
    }
}
