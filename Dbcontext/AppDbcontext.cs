using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace EFCore02.Dbcontext;
using EFCore02.Modles;

    internal class AppDbcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EFCore02;Trusted_Connection=True;");
        }
     public DbSet<Modles.Attendee> Attendees { get; set; }
     public DbSet<Modles.Badge> Badges { get; set; }
     public DbSet<Modles.Event> Events { get; set; }
     public DbSet<Modles.Organizer> organizers { get; set; }
    public DbSet<Modles.OrganizerProfile> organizerProfiles { get; set; }

   

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(e =>
    {
        e.HasOne(e => e.Organizer)
            .WithMany(o => o.Events)
            .HasForeignKey(e => e.OrgId);
    });
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbcontext).Assembly);


    }

}

