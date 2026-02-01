using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyCLBPick.Model.Entity;

public class PickleballDBContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Members> Members { get; set; }
    public DbSet<TransactionCategories> TransactionCategories { get; set; }
    public DbSet<Transactions> Transactions { get; set; }
    public DbSet<Challenges> Challenges { get; set; }
    public DbSet<Participants> Participants { get; set; }
    public DbSet<Matches> Matches { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<Bookings> Bookings { get; set; }

    public PickleballDBContext(DbContextOptions<PickleballDBContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        //Change name Identity
        builder.Entity<IdentityUser>().ToTable("185_Users");
        builder.Entity<IdentityRole>().ToTable("185_Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("185_UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("185_UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("185_UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("185_RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("185_UserTokens");

        //Change name entity
        builder.Entity<Members>().ToTable("185_Members");
        builder.Entity<TransactionCategories>().ToTable("185_TransactionCategories");
        builder.Entity<Transactions>().ToTable("185_Transactions");
        builder.Entity<Challenges>().ToTable("185_Challenges");
        builder.Entity<Matches>().ToTable("185_Matches");
        builder.Entity<Participants>().ToTable("185_Participants");
        builder.Entity<News>().ToTable("185_News");
        builder.Entity<Bookings>().ToTable("185_Bookings");

        //Set FK table
        builder.Entity<Members>()
            .HasOne(m => m.IdentityUser)
            .WithMany()
            .HasForeignKey(m => m.IdentityUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Transactions>()
            .HasOne(t => t.TransactionCategories)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Challenges>()
            .HasOne(t => t.IdentityUser)
            .WithMany()
            .HasForeignKey(t => t.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Entity<Participants>()
            .HasOne(t => t.Challenges)
            .WithMany()
            .HasForeignKey(t => t.ChallengeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Participants>()
            .HasOne(t => t.Members)
            .WithMany()
            .HasForeignKey(t => t.MemberId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<Matches>()
            .HasOne(m => m.Winner1)
            .WithMany()
            .HasForeignKey(m => m.Winner1Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matches>()
            .HasOne(m => m.Winner2)
            .WithMany()
            .HasForeignKey(m => m.Winner2Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matches>()
            .HasOne(m => m.Loser1)
            .WithMany()
            .HasForeignKey(m => m.Loser1Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matches>()
            .HasOne(m => m.Loser2)
            .WithMany()
            .HasForeignKey(m => m.Loser2Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matches>()
            .HasOne(m => m.Challenge)
            .WithMany()
            .HasForeignKey(m => m.ChallengeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
