using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Entities;

namespace TheatreAds.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    protected AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();
    public DbSet<State> States => Set<State>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Theatre> Theatres => Set<Theatre>();
    public DbSet<TheatreScreen> TheatreScreens => Set<TheatreScreen>();
    public DbSet<AdvertisingFormat> AdvertisingFormats => Set<AdvertisingFormat>();
    public DbSet<TheatreAdvertisingFormat> TheatreAdvertisingFormats => Set<TheatreAdvertisingFormat>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
    public DbSet<EnquiryTheatre> EnquiryTheatres => Set<EnquiryTheatre>();
    public DbSet<EnquiryRemark> EnquiryRemarks => Set<EnquiryRemark>();
    public DbSet<Quotation> Quotations => Set<Quotation>();
    public DbSet<EmailSetting> EmailSettings => Set<EmailSetting>();
    public DbSet<AdminActivityLog> AdminActivityLogs => Set<AdminActivityLog>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<MoviePoster> MoviePosters => Set<MoviePoster>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminUser>(e =>
        {
            e.ToTable("AdminUsers");
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.Role).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<StaffUser>(e =>
        {
            e.ToTable("StaffUsers");
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.MobileNumber).HasMaxLength(25);
            e.Property(x => x.Designation).HasMaxLength(100);
            e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.Role).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<State>(e =>
        {
            e.ToTable("States");
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Code).HasMaxLength(10);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<City>(e =>
        {
            e.ToTable("Cities");
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.HasIndex(x => new { x.StateId, x.Name }).IsUnique();
            e.HasOne(x => x.State)
                .WithMany(s => s.Cities)
                .HasForeignKey(x => x.StateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Theatre>(e =>
        {
            e.ToTable("Theatres");
            e.Property(x => x.TheatreCode).HasMaxLength(30).IsRequired();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.CinemaChain).HasMaxLength(150);
            e.Property(x => x.Address).HasMaxLength(500).IsRequired();
            e.Property(x => x.PinCode).HasMaxLength(15).IsRequired();
            e.Property(x => x.ContactPerson).HasMaxLength(150);
            e.Property(x => x.ContactNumber).HasMaxLength(25);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.ImageUrl).HasMaxLength(500);

            e.HasIndex(x => x.TheatreCode).IsUnique();
            e.HasIndex(x => new { x.StateId, x.CityId, x.IsActive });
            e.HasIndex(x => x.Name);

            e.HasOne(x => x.State)
                .WithMany(s => s.Theatres)
                .HasForeignKey(x => x.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.City)
                .WithMany(c => c.Theatres)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TheatreScreen>(e =>
        {
            e.ToTable("TheatreScreens");
            e.Property(x => x.ScreenName).HasMaxLength(100).IsRequired();
            e.Property(x => x.ScreenType).HasMaxLength(50);
            e.HasOne(x => x.Theatre)
                .WithMany(t => t.Screens)
                .HasForeignKey(x => x.TheatreId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdvertisingFormat>(e =>
        {
            e.ToTable("AdvertisingFormats");
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Description).HasMaxLength(600);
            e.Property(x => x.IconName).HasMaxLength(80);
            e.Property(x => x.SampleImageUrl).HasMaxLength(500);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<TheatreAdvertisingFormat>(e =>
        {
            e.ToTable("TheatreAdvertisingFormats");
            e.HasIndex(x => new { x.TheatreId, x.AdvertisingFormatId }).IsUnique();
            e.HasOne(x => x.Theatre)
                .WithMany(t => t.TheatreFormats)
                .HasForeignKey(x => x.TheatreId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.AdvertisingFormat)
                .WithMany(f => f.TheatreFormats)
                .HasForeignKey(x => x.AdvertisingFormatId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("Customers");
            e.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
            e.Property(x => x.MobileNumber).HasMaxLength(25).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.CompanyName).HasMaxLength(200);
            e.Property(x => x.InvoiceAddress).HasMaxLength(500);
            e.Property(x => x.GstNumber).HasMaxLength(30);
            e.Property(x => x.GstCompanyName).HasMaxLength(200);
            e.Property(x => x.PasswordHash).HasMaxLength(500);
            e.HasIndex(x => x.Email);
            e.HasIndex(x => x.MobileNumber);
        });

        modelBuilder.Entity<Enquiry>(e =>
        {
            e.ToTable("Enquiries");
            e.Property(x => x.EnquiryCode).HasMaxLength(30).IsRequired();
            e.Property(x => x.Message).HasMaxLength(2000);
            e.Property(x => x.Status).HasMaxLength(40).IsRequired();
            e.Property(x => x.CampaignFromDate).HasColumnType("date");
            e.Property(x => x.CampaignToDate).HasColumnType("date");

            e.HasIndex(x => x.EnquiryCode).IsUnique();
            e.HasIndex(x => new { x.Status, x.CreatedAt });
            e.HasIndex(x => new { x.StateId, x.CityId });

            e.HasOne(x => x.Customer)
                .WithMany(c => c.Enquiries)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.State)
                .WithMany(s => s.Enquiries)
                .HasForeignKey(x => x.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.City)
                .WithMany(c => c.Enquiries)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.AdvertisingFormat)
                .WithMany(f => f.Enquiries)
                .HasForeignKey(x => x.AdvertisingFormatId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.AssignedStaff)
                .WithMany(s => s.AssignedEnquiries)
                .HasForeignKey(x => x.AssignedStaffId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<EnquiryTheatre>(e =>
        {
            e.ToTable("EnquiryTheatres");
            e.HasIndex(x => new { x.EnquiryId, x.TheatreId }).IsUnique();
            e.HasOne(x => x.Enquiry)
                .WithMany(eq => eq.EnquiryTheatres)
                .HasForeignKey(x => x.EnquiryId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Theatre)
                .WithMany(t => t.EnquiryTheatres)
                .HasForeignKey(x => x.TheatreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EnquiryRemark>(e =>
        {
            e.ToTable("EnquiryRemarks");
            e.Property(x => x.RemarkText).HasMaxLength(2000).IsRequired();
            e.Property(x => x.CreatedByName).HasMaxLength(150).IsRequired();
            e.Property(x => x.CreatedByRole).HasMaxLength(50).IsRequired();
            e.HasOne(x => x.Enquiry)
                .WithMany(eq => eq.Remarks)
                .HasForeignKey(x => x.EnquiryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Quotation>(e =>
        {
            e.ToTable("Quotations");
            e.Property(x => x.QuotationNumber).HasMaxLength(40).IsRequired();
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Currency).HasMaxLength(10).IsRequired();
            e.Property(x => x.PdfFilePath).HasMaxLength(500);
            e.Property(x => x.Notes).HasMaxLength(1500);
            e.Property(x => x.CreatedByName).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.QuotationNumber).IsUnique();
            e.HasOne(x => x.Enquiry)
                .WithMany(eq => eq.Quotations)
                .HasForeignKey(x => x.EnquiryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmailSetting>(e =>
        {
            e.ToTable("EmailSettings");
            e.Property(x => x.SmtpHost).HasMaxLength(200).IsRequired();
            e.Property(x => x.SenderName).HasMaxLength(150).IsRequired();
            e.Property(x => x.SenderEmail).HasMaxLength(200).IsRequired();
            e.Property(x => x.Username).HasMaxLength(200).IsRequired();
            e.Property(x => x.EncryptedPassword).HasMaxLength(1000).IsRequired();
            e.Property(x => x.AdminNotificationEmail).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<AdminActivityLog>(e =>
        {
            e.ToTable("AdminActivityLogs");
            e.Property(x => x.ActorName).HasMaxLength(150).IsRequired();
            e.Property(x => x.ActorRole).HasMaxLength(50).IsRequired();
            e.Property(x => x.Action).HasMaxLength(100).IsRequired();
            e.Property(x => x.EntityType).HasMaxLength(100).IsRequired();
            e.Property(x => x.EntityId).HasMaxLength(50);
            e.Property(x => x.Details).HasMaxLength(1000);
            e.Property(x => x.IpAddress).HasMaxLength(64);
            e.HasIndex(x => x.CreatedAt);
        });

        modelBuilder.Entity<SiteSetting>(e =>
        {
            e.ToTable("SiteSettings");
            e.Property(x => x.CompanyName).HasMaxLength(150).IsRequired();
            e.Property(x => x.OfficeTitle).HasMaxLength(150).IsRequired();
            e.Property(x => x.AddressLine).HasMaxLength(500).IsRequired();
            e.Property(x => x.ShortAddress).HasMaxLength(250).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(50).IsRequired();
            e.Property(x => x.AlternatePhone).HasMaxLength(50);
            e.Property(x => x.ContactEmail).HasMaxLength(200).IsRequired();
            e.Property(x => x.ContactPointName).HasMaxLength(150);
            e.Property(x => x.BusinessHours).HasMaxLength(150);
        });

        modelBuilder.Entity<MoviePoster>(e =>
        {
            e.ToTable("MoviePosters");
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Language).HasMaxLength(80);
            e.Property(x => x.Genre).HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(600);
            e.Property(x => x.PosterUrl).HasMaxLength(500);
            e.HasIndex(x => new { x.IsActive, x.ReleaseDate });
        });
    }
}
