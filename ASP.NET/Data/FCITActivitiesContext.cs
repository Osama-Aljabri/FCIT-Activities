using FCITActivities.Models;
using Microsoft.EntityFrameworkCore;

namespace FCITActivities.Data
{
    public class FCITActivitiesContext : DbContext
    {
        public FCITActivitiesContext(DbContextOptions<FCITActivitiesContext> options)
            : base(options)
        {
        }

        public DbSet<Activity> Activities { get; set; } = default!;

        public DbSet<ClubRegistration> ClubRegistrations { get; set; } = default!;
    }
}
