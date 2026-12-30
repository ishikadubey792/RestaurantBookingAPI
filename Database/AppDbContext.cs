using Microsoft.EntityFrameworkCore;
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Restaurant> Restaurants { get; set; }

        public DbSet<RestaurantTable> RestaurantTables { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<OperatingHour> OperatingHours { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }

        public DbSet<Wishlist> Wishlists { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<RestaurantImage> RestaurantImages { get; set; }

        // Provides access to restaurant menu images in the database.
        public DbSet<MenuImage> MenuImages { get; set; }

        public DbSet<Cuisine> Cuisines { get; set; }

        public DbSet<RestaurantCuisine> RestaurantCuisines { get; set; }


        public DbSet<LegalDocument> LegalDocuments { get; set; }

        public DbSet<UserLegalAcceptance> UserLegalAcceptances { get; set; }


        public DbSet<RestaurantReview> RestaurantReviews { get; set; }

        public DbSet<RestaurantReviewReply> RestaurantReviewReplies { get; set; }


        // Provides access to individual review AI analysis records.
        public DbSet<ReviewAIAnalysis> ReviewAIAnalyses { get; set; }

        // Provides access to restaurant-level AI insights and history.
        public DbSet<RestaurantAIInsights> RestaurantAIInsights { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Restaurant>()
                .ToTable("Restaurant");

            modelBuilder.Entity<Restaurant>()
                    .Property(r => r.Latitude)
                    .HasPrecision(9, 6);

            modelBuilder.Entity<Restaurant>()
                .Property(r => r.Longitude)
                .HasPrecision(9, 6);

            modelBuilder.Entity<RestaurantTable>()
                .ToTable("RestaurantTable");

            modelBuilder.Entity<Customer>()
                .ToTable("Customer");

            modelBuilder.Entity<Customer>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .ToTable("Booking");

            modelBuilder.Entity<OperatingHour>()
                .ToTable("OperatingHour");

            modelBuilder.Entity<User>().ToTable("Users");

            modelBuilder.Entity<PasswordResetOtp>()
                .ToTable("PasswordResetOtps");

            modelBuilder.Entity<PasswordResetOtp>()
                .HasOne(otp => otp.User)
                .WithMany()
                .HasForeignKey(otp => otp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PasswordResetOtp>()
                .HasIndex(otp => new { otp.UserId, otp.IsUsed });


            modelBuilder.Entity<Wishlist>()
                .ToTable("Wishlists");

            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.Restaurant)
                .WithMany()
                .HasForeignKey(w => w.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate restaurant entries for the same user
            modelBuilder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.RestaurantId })
                .IsUnique();

            modelBuilder.Entity<Payment>()
                 .ToTable("Payments");

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany()
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.TransactionId)
                .IsUnique()
                .HasFilter("[TransactionId] IS NOT NULL");

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.BookingId)
                .IsUnique();


            // Restaurant → Owner (User)
            modelBuilder.Entity<Restaurant>()
                .HasOne(r => r.Owner)
                .WithMany()
                .HasForeignKey(r => r.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);


            // Restaurant → Restaurant Images
            modelBuilder.Entity<RestaurantImage>()
                .ToTable("RestaurantImage");

            modelBuilder.Entity<RestaurantImage>()
                .HasOne(i => i.Restaurant)
                .WithMany(r => r.Images)
                .HasForeignKey(i => i.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);


            // Restaurant → Menu Images
            modelBuilder.Entity<MenuImage>()
                .ToTable("MenuImage");

            modelBuilder.Entity<MenuImage>()
                .HasOne(m => m.Restaurant)
                .WithMany(r => r.MenuImages)
                .HasForeignKey(m => m.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);


            // Cuisine
            modelBuilder.Entity<Cuisine>()
                .ToTable("Cuisine");

            modelBuilder.Entity<Cuisine>()
                .HasIndex(c => c.Name)
                .IsUnique();


            // Restaurant → Cuisines mapping
            modelBuilder.Entity<RestaurantCuisine>()
                .ToTable("RestaurantCuisine");

            modelBuilder.Entity<RestaurantCuisine>()
                .HasOne(rc => rc.Restaurant)
                .WithMany(r => r.RestaurantCuisines)
                .HasForeignKey(rc => rc.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RestaurantCuisine>()
                .HasOne(rc => rc.Cuisine)
                .WithMany(c => c.RestaurantCuisines)
                .HasForeignKey(rc => rc.CuisineId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RestaurantCuisine>()
                .HasIndex(rc => new { rc.RestaurantId, rc.CuisineId })
                .IsUnique();



            // Legal document configuration.
            modelBuilder.Entity<LegalDocument>()
                .ToTable("LegalDocuments");

            modelBuilder.Entity<LegalDocument>()
                .HasIndex(d => new { d.DocumentType, d.Version })
                .IsUnique();

            modelBuilder.Entity<LegalDocument>()
                .HasIndex(d => d.DocumentType)
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            // User legal acceptance configuration.
            modelBuilder.Entity<UserLegalAcceptance>()
                .ToTable("UserLegalAcceptances");

            modelBuilder.Entity<UserLegalAcceptance>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserLegalAcceptance>()
                .HasOne(a => a.LegalDocument)
                .WithMany(d => d.UserAcceptances)
                .HasForeignKey(a => a.LegalDocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserLegalAcceptance>()
                .HasIndex(a => new { a.UserId, a.LegalDocumentId })
                .IsUnique();



            // Restaurant Review configuration
            modelBuilder.Entity<RestaurantReview>()
                .ToTable("RestaurantReviews", table =>
                {
                    table.HasCheckConstraint(
                        "CK_RestaurantReviews_Rating",
                        "[Rating] >= 1 AND [Rating] <= 5");

                    table.HasCheckConstraint(
                        "CK_RestaurantReviews_Status",
                        "[Status] IN ('Published', 'Pending', 'Hidden')");
                });

            // Review → Restaurant
            modelBuilder.Entity<RestaurantReview>()
                .HasOne(r => r.Restaurant)
                .WithMany()
                .HasForeignKey(r => r.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review → Customer
            modelBuilder.Entity<RestaurantReview>()
                .HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review → Booking
            modelBuilder.Entity<RestaurantReview>()
                .HasOne(r => r.Booking)
                .WithMany()
                .HasForeignKey(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // One booking can have only one review
            modelBuilder.Entity<RestaurantReview>()
                .HasIndex(r => r.BookingId)
                .IsUnique();

            // Comment configuration
            modelBuilder.Entity<RestaurantReview>()
                .Property(r => r.Comment)
                .HasMaxLength(1000)
                .IsRequired();

            // Status configuration
            modelBuilder.Entity<RestaurantReview>()
                .Property(r => r.Status)
                .HasMaxLength(20)
                .IsRequired();

            // CreatedAt is mandatory
            modelBuilder.Entity<RestaurantReview>()
                .Property(r => r.CreatedAt)
                .IsRequired();




            // Restaurant Review Reply configuration
            modelBuilder.Entity<RestaurantReviewReply>()
                .ToTable("RestaurantReviewReplies");

            // Reply → Review (One-to-One)
            modelBuilder.Entity<RestaurantReviewReply>()
                .HasOne(r => r.Review)
                .WithOne(r => r.OwnerReply)
                .HasForeignKey<RestaurantReviewReply>(r => r.ReviewId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reply → Owner (User)
            modelBuilder.Entity<RestaurantReviewReply>()
                .HasOne(r => r.Owner)
                .WithMany()
                .HasForeignKey(r => r.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // One review can have only one owner reply.
            modelBuilder.Entity<RestaurantReviewReply>()
                .HasIndex(r => r.ReviewId)
                .IsUnique();

            // Reply configuration
            modelBuilder.Entity<RestaurantReviewReply>()
                .Property(r => r.Reply)
                .HasMaxLength(1000)
                .IsRequired();

            modelBuilder.Entity<RestaurantReviewReply>()
                .Property(r => r.CreatedAt)
                .IsRequired();


            // Review AI Analysis configuration.
            modelBuilder.Entity<ReviewAIAnalysis>()
                .ToTable("ReviewAIAnalysis");

            // Review AI Analysis → Restaurant Review (One-to-One).
            modelBuilder.Entity<ReviewAIAnalysis>()
                .HasOne(a => a.Review)
                .WithOne()
                .HasForeignKey<ReviewAIAnalysis>(a => a.ReviewId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent multiple AI analysis records for one review.
            modelBuilder.Entity<ReviewAIAnalysis>()
                .HasIndex(a => a.ReviewId)
                .IsUnique();



            // Restaurant AI Insights configuration.
            modelBuilder.Entity<RestaurantAIInsights>()
                .ToTable("RestaurantAIInsights");

            // Restaurant AI Insights → Restaurant (Many-to-One).
            modelBuilder.Entity<RestaurantAIInsights>()
                .HasOne(i => i.Restaurant)
                .WithMany()
                .HasForeignKey(i => i.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Improve restaurant-wise insights history retrieval.
            modelBuilder.Entity<RestaurantAIInsights>()
                .HasIndex(i => new { i.RestaurantId, i.CreatedAt })
                .IsDescending(false, true)
                .HasDatabaseName("IX_RestaurantAIInsights_RestaurantId_CreatedAt");


            // Configure ReviewAIAnalysis properties.
            modelBuilder.Entity<ReviewAIAnalysis>(entity =>
            {
                entity.Property(a => a.OverallSentiment)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(a => a.Summary)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(a => a.FoodSentiment)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(a => a.ServiceSentiment)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(a => a.AmbienceSentiment)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(a => a.PricingSentiment)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(a => a.AspectEvidence)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();

                entity.Property(a => a.OverallConfidence)
                    .HasPrecision(5, 2)
                    .IsRequired();

                entity.Property(a => a.AspectConfidence)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();

                entity.Property(a => a.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .IsRequired();
            });



            // Configure RestaurantAIInsights properties.
            modelBuilder.Entity<RestaurantAIInsights>(entity =>
            {
                entity.Property(i => i.PositiveFeedback)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();

                entity.Property(i => i.NegativeFeedback)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();

                entity.Property(i => i.SourceReviewIds)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();

                entity.Property(i => i.ReviewsAnalysed)
                    .IsRequired();

                entity.Property(i => i.AnalysisStatus)
                    .HasMaxLength(20)
                    .HasDefaultValue("Pending")
                    .IsRequired();

                entity.Property(i => i.AnalysisVersion)
                    .HasDefaultValue(1)
                    .IsRequired();

                entity.Property(i => i.ModelName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(i => i.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .IsRequired();

                entity.Property(i => i.CompletedAt)
                    .HasColumnType("datetime2");
            });


        }


    }
}