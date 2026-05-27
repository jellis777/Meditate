using Meditate.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<BiblePlan> BiblePlans => Set<BiblePlan>();
    public DbSet<BiblePlanDay> BiblePlanDays => Set<BiblePlanDay>();
    public DbSet<BiblePlanDayReading> BiblePlanDayReadings => Set<BiblePlanDayReading>();
    public DbSet<UserPlan> UserPlans => Set<UserPlan>();
    public DbSet<DailyMeditation> DailyMeditations => Set<DailyMeditation>();
    public DbSet<VerseSelection> VerseSelections => Set<VerseSelection>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<PrayerItem> PrayerItems => Set<PrayerItem>();
    public DbSet<ActionItem> ActionItems => Set<ActionItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Identity creates its own tables and relationships first

        builder.Entity<BiblePlan>()
            .HasMany(plan => plan.Days)
            .WithOne(day => day.BiblePlan)
            .HasForeignKey(day => day.BiblePlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<BiblePlanDay>()
            .HasMany(day => day.Readings)
            .WithOne(reading => reading.BiblePlanDay)
            .HasForeignKey(reading => reading.BiblePlanDayId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserPlan>()
            .HasOne(userPlan => userPlan.User)
            .WithMany(user => user.UserPlans)
            .HasForeignKey(userPlan => userPlan.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserPlan>()
            .HasOne(userPlan => userPlan.BiblePlan)
            .WithMany(plan => plan.UserPlans)
            .HasForeignKey(userPlan => userPlan.BiblePlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<BiblePlanDay>()
            .HasIndex(day => new { day.BiblePlanId, day.DayNumber })
            .IsUnique();

        builder.Entity<BiblePlanDayReading>()
            .HasIndex(reading => new { reading.BiblePlanDayId, reading.SortOrder })
            .IsUnique();

        builder.Entity<UserPlan>()
            .HasIndex(userPlan => new { userPlan.UserId, userPlan.IsActive });

        builder.Entity<DailyMeditation>()
            .HasOne(meditation => meditation.User)
            .WithMany(user => user.DailyMeditations)
            .HasForeignKey(meditation => meditation.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<DailyMeditation>()
            .HasOne(meditation => meditation.BiblePlanDay)
            .WithMany(day => day.DailyMeditations)
            .HasForeignKey(meditation => meditation.BiblePlanDayId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DailyMeditation>()    // One daily Meditation per user per day
            .HasIndex(meditation => new { meditation.UserId, meditation.MeditationDate })
            .IsUnique();

        builder.Entity<VerseSelection>()
            .HasOne(selection => selection.DailyMeditation)
            .WithMany(meditation => meditation.VerseSelections)
            .HasForeignKey(selection => selection.DailyMeditationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<VerseSelection>()
            .HasIndex(selection => new { selection.DailyMeditationId, selection.ReferenceLabel });

        builder.Entity<JournalEntry>()
            .HasOne(entry => entry.DailyMeditation)
            .WithMany(meditation => meditation.JournalEntries)
            .HasForeignKey(entry => entry.DailyMeditationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<JournalEntry>()
            .HasIndex(entry => new { entry.DailyMeditationId, entry.CreatedAt });

        builder.Entity<PrayerItem>()
            .HasOne(item => item.DailyMeditation)
            .WithMany(meditation => meditation.PrayerItems)
            .HasForeignKey(item => item.DailyMeditationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<PrayerItem>()
            .HasIndex(item => new { item.DailyMeditationId, item.IsCompleted });

        builder.Entity<ActionItem>()
            .HasOne(item => item.DailyMeditation)
            .WithMany(meditation => meditation.ActionItems)
            .HasForeignKey(item => item.DailyMeditationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
