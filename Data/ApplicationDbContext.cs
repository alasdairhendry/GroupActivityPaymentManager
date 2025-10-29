using Domain.Models.Dbos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    // dotnet ef migrations add '' -p Data -s WebApp
    // dotnet ef migrations remove -p Data -s WebApp     
    // dotnet ef database update '' -p Data -s WebApp

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
        base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Due>(entity =>
        {
            entity.HasOne(e => e.Member)
                .WithMany(e => e.Dues)
                .HasForeignKey(e => e.MemberId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Activity)
                .WithMany(e => e.Dues)
                .HasForeignKey(e => e.ActivityId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Transaction>(entity =>
        {
            entity.HasOne<Member>(e => e.Member)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.MemberId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Activity>(e => e.Activity)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.ActivityId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<Member>()
            .HasMany(e => e.Activities)
            .WithMany(e => e.Members)
            .UsingEntity<ActivityMemberJoin>(
                r => r.HasOne<Activity>(e => e.Activity).WithMany(e => e.ActivityMemberJoins).HasForeignKey(e => e.ActivityId).OnDelete(DeleteBehavior.Cascade),
                l => l.HasOne<Member>(e => e.Member).WithMany(e => e.ActivityMemberJoins).HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.NoAction)
            );
        
        builder.Entity<Due>()
            .HasMany(e => e.DueTransactions)
            .WithOne(e=>e.Due)
            .HasForeignKey(e => e.DueId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);
            
        builder.Entity<Transaction>()
            .HasMany(e => e.DueTransactions)
            .WithOne(e=>e.Transaction)
            .HasForeignKey(e => e.TransactionId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);
        
        // .UsingEntity<TransactionDueJoin>(
        // r => r.HasOne<Due>(e => e.Due).WithMany(e => e.TransactionDueJoins).HasForeignKey(e => e.DueId).OnDelete(DeleteBehavior.NoAction),
        // l => l.HasOne<Transaction>(e => e.Transaction).WithMany(e => e.TransactionDueJoins).HasForeignKey(e => e.TransactionId).OnDelete(DeleteBehavior.NoAction)
        // );

        /* builder.Entity<Transaction>()
            .HasOne(e => e.Due)
            .WithMany(e => e.Transactions)
            .HasForeignKey(e => e.DueId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<ClubMembershipDbo>()
        .HasOne(e => e.Club)
        .WithMany(e => e.Memberships)
        .HasForeignKey(e => e.ClubId)
        .IsRequired();

        // builder.Entity<ClubMembershipDbo>()
        //     .HasOne(e => e.User)
        //     .WithMany(e => e.ClubMemberships)
        //     .HasForeignKey(e => e.UserId)
        //     .IsRequired();
        //
        // builder.Entity<ClubDbo>()
        //     .HasMany(e => e.Invitations)
        //     .WithOne(e => e.TargetClub)
        //     .HasForeignKey(e => e.TargetClubId)
        //     .IsRequired();
        //
        // builder.Entity<ApplicationUserDbo>()
        //     .HasMany(e => e.Invitations)
        //     .WithOne(e => e.TargetUser)
        //     .HasForeignKey(e => e.TargetUserId)
        //     .IsRequired();
        */
    }

    public new DbSet<ApplicationUser> Users { get; set; }
    public DbSet<Activity> Activities { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Due> Dues { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<DueTransaction> DueTransactions { get; set; }
    public DbSet<Test> Test { get; set; }
}