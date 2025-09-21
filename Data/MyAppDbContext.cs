using Microsoft.EntityFrameworkCore;

namespace BlazorAppTOdo.Data
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options) : base(options)
        {
        }

        public DbSet<ToDoItem> ToDoItems { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ToDoItem>()
                .HasOne(t => t.Parent)
                .WithMany(t => t.SubTasks)
                .HasForeignKey(t => t.ParentId)
                .OnDelete(DeleteBehavior.Cascade); 

            modelBuilder.Entity<ToDoItem>()
                .HasIndex(t => t.ParentId); 
        }
    }
}