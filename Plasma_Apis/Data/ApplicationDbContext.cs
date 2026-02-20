using Microsoft.EntityFrameworkCore;
using Plasma_Apis.Models;
using System.Reflection.Emit;
using static Plasma_Apis.Models.Event;

namespace Plasma_Apis.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<ActivityType> ActivityTypes => Set<ActivityType>();
        public DbSet<ActvitySubtype> ActivitySubTypes => Set<ActvitySubtype>();
        public DbSet<Sector> Sectors => Set<Sector>();
        public DbSet<SubDivision> SubDivisions => Set<SubDivision>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<AppUser> Users => Set<AppUser>();

        public DbSet<Department> Departments => Set<Department>();
        public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();

        public DbSet<EventEmployee> EventEmployees => Set<EventEmployee>();
        public DbSet<EventActivityType> EventActivityTypes => Set<EventActivityType>();
        public DbSet<EventActivitySubType> EventActivitySubTypes => Set<EventActivitySubType>();
        public DbSet<EventSector> EventSectors => Set<EventSector>();
        public DbSet<EventSubDivision> EventSubDivisions => Set<EventSubDivision>();


        public DbSet<DashboardRawDataRecord> DashboardRawDataRecords { get; set; }



        public DbSet<StatusUpdateHistory> StatusUpdateHistories { get; set; }

        public DbSet<EnquiryHandover> EnquiryHandovers { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {


            base.OnModelCreating(mb);

            // ❌ Do NOT remove FKs
            // (that foreach loop must be deleted)

            mb.Entity<StatusUpdateHistory>(e =>
            {
                e.ToTable("status_update_history", "dbo");

                e.HasKey(x => x.Id);

                e.Property(x => x.Id)
                    .HasColumnName("id");

                e.Property(x => x.EnquiryId)
                    .HasColumnName("enquiry_id");

                e.Property(x => x.StatusUpdate)
                    .HasColumnName("status_update");

                e.Property(x => x.StatusUpdateDate)
                    .HasColumnName("status_update_date");

                e.Property(x => x.UpdatedBy)
                    .HasColumnName("updated_by");

                e.Property(x => x.Remarks)
                    .HasColumnName("remarks");

                // 🔥 VERY IMPORTANT PART
                e.HasOne(x => x.Enquiry)
                    .WithMany(x => x.StatusUpdates)
                    .HasForeignKey(x => x.EnquiryId)
                    .HasConstraintName("FK_StatusUpdate_Enquiry");
            });




            // CalendarEvent
            mb.Entity<CalendarEvent>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => new { x.StartUtc, x.EndUtc });

                e.HasOne(x => x.Sector)
                    .WithMany()
                    .HasForeignKey(x => x.SectorId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.SubDivision)
                    .WithMany()
                    .HasForeignKey(x => x.SubDivisionId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.InchargeEmployee)
                    .WithMany()
                    .HasForeignKey(x => x.InchargeEmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // EventEmployee (composite PK)
            mb.Entity<EventEmployee>(e =>
            {
                e.HasKey(x => new { x.CalendarEventId, x.EmployeeId });

                e.HasOne(x => x.CalendarEvent)
                    .WithMany(x => x.EventEmployees)
                    .HasForeignKey(x => x.CalendarEventId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Employee)
                    .WithMany()
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // EventActivityType (composite PK)
            mb.Entity<EventActivityType>(e =>
            {
                e.HasKey(x => new { x.CalendarEventId, x.ActivityTypeId });

                e.HasOne(x => x.CalendarEvent)
                    .WithMany(x => x.EventActivities)
                    .HasForeignKey(x => x.CalendarEventId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.ActivityType)
                    .WithMany()
                    .HasForeignKey(x => x.ActivityTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            mb.Entity<DashboardRawDataRecord>(e =>
            {
                e.ToTable("dashboard_rawdatarecord", "dbo");
                e.HasKey(x => x.Id);
            });


            //mb.Entity<DashboardRawDataRecord>()
            //    .Property(x => x.FileName)
            //    .HasColumnName("FileName")
            //    .IsRequired();

            // EventActivitySubType (composite PK & composite FK to EventActivityType)
            mb.Entity<EventActivitySubType>(e =>
            {
                e.HasKey(x => new { x.CalendarEventId, x.ActivityTypeId, x.ActivitySubTypeId });

                e.HasOne(x => x.CalendarEventActivity)
                    .WithMany(x => x.SubTypes)
                    .HasForeignKey(x => new { x.CalendarEventId, x.ActivityTypeId })
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.ActivitySubType)
                    .WithMany()
                    .HasForeignKey(x => x.ActivitySubTypeId)
                    .OnDelete(DeleteBehavior.Restrict);


            });
        }
    }
}