using FinalProject.Enums;
using Microsoft.EntityFrameworkCore;
namespace FinalProject.Model
{
    public class SystemContext:DbContext
    {
        public SystemContext( DbContextOptions<SystemContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Registrations> Registrations { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=.;Initial Catalog=FinalProject;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
        }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                  new User
                  {
                      U_Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                      FullName = "Admin",
                      Email = "admin@gmail.com",
                      PasswordHash = "123",
                      Roles = UserRoles.Admin,
                      CreatedAt=DateTime.Parse("03:45:33")
                  },
                   new User
                   {
                       U_Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                       FullName = "Speaker",
                       Email = "speaker@gmail.com",
                       PasswordHash = "123",
                       Roles = UserRoles.Speaker,
                       CreatedAt = DateTime.Parse("05:45:11")
                   },
                    new User
                    {
                        U_Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                        FullName = "Attendee",
                        Email = "user@gmail.com",
                        PasswordHash = "123",
                        Roles = UserRoles.Attendee,
                        CreatedAt = DateTime.Parse("11:55:13")
                    }

                );

            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    E_Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    OrganizedId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Title = "IEE",
                    Description= "Student Activity",
                    Location= "New Cairo Academy",
                    StartDate= DateTime.Parse("2026-05-14"),
                    EndDate=DateTime.Parse("2026-05-15"),
                    Statue= EventStatues.Published

                },
                 new Event
                 {
                     E_Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                     OrganizedId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                     Title = "Icpc",
                     Description = "Student Activity",
                     Location = "New Cairo Academy",
                     StartDate = DateTime.Parse("2026-06-14"),
                     EndDate = DateTime.Parse("2026-06-15"),
                     Statue = EventStatues.Published

                 }

                );

            modelBuilder.Entity<Session>().HasData(
                new Session
                {
                    S_Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    EventId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    SpeakerId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Title = "BackEnd",
                    Description = "programming",
                    StartTime = DateTime.Parse("2:30:00"),
                    EndTime = DateTime.Parse("04:00:00"),
                    Capacity = 4,
                    RegistedCount = 1,
                    Room=2

                }

                );

            modelBuilder.Entity<Registrations>().HasData(
                new Registrations
                {
                    R_Id=Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    UserId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    SessionId= Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    RegistedAt=DateTime.Parse("2026-06-9"),
                    IsCancelled=false
                }
 
                );

            modelBuilder.Entity<Notification>().HasData(
                new Notification
                {
                    N_Id=Guid.Parse("88888888-8888-8888-8888-888888888888"),
                    UserId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Message= "Event IEEE date 2026-05-14 in New Cairo Academy",
                    Type= "SessionFull",
                    IsRead=false,
                    SentAt=DateTime.Parse("05:44:21")
                }
                
                );
        }
    }
}
