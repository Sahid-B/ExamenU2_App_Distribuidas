using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NetflixApp.Models;

namespace NetflixApp.Data;

public partial class NetflixContext : DbContext
{
    public NetflixContext(DbContextOptions<NetflixContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Season> Seasons { get; set; }

    public virtual DbSet<TvShow> TvShows { get; set; }

    public virtual DbSet<ViewSummary> ViewSummaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("movie_pkey");

            entity.ToTable("movie");

            entity.HasIndex(e => new { e.Title, e.Runtime }, "idx_movie_title_runtime");

            entity.Property(e => e.Id)
                .HasComment("Primary unique identifier")
                .HasColumnName("id");
            entity.Property(e => e.AvailableGlobally)
                .HasComment("A flag that indicates if this title is available outside US")
                .HasColumnName("available_globally");
            entity.Property(e => e.CreatedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was created")
                .HasColumnName("created_date");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Locale)
                .HasMaxLength(10)
                .HasComment("The original language/region of the movie")
                .HasColumnName("locale");
            entity.Property(e => e.ModifiedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was last modified")
                .HasColumnName("modified_date");
            entity.Property(e => e.OriginalTitle)
                .HasMaxLength(255)
                .HasComment("The movie title in its original language")
                .HasColumnName("original_title");
            entity.Property(e => e.ReleaseDate)
                .HasComment("Date when this title was released")
                .HasColumnName("release_date");
            entity.Property(e => e.Runtime)
                .HasComment("The total runtime in minutes")
                .HasColumnName("runtime");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasComment("The movie title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Season>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("season_pkey");

            entity.ToTable("season");

            entity.HasIndex(e => e.TvShowId, "fk_season_tv_show_id");

            entity.HasIndex(e => new { e.Title, e.Runtime }, "idx_season_title_runtime");

            entity.Property(e => e.Id)
                .HasComment("Primary unique identifier")
                .HasColumnName("id");
            entity.Property(e => e.CreatedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was created")
                .HasColumnName("created_date");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.ModifiedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was last modified")
                .HasColumnName("modified_date");
            entity.Property(e => e.OriginalTitle)
                .HasMaxLength(255)
                .HasComment("The season title in its original language")
                .HasColumnName("original_title");
            entity.Property(e => e.ReleaseDate)
                .HasComment("Date when this title was released")
                .HasColumnName("release_date");
            entity.Property(e => e.Runtime)
                .HasComment("The total runtime in minutes")
                .HasColumnName("runtime");
            entity.Property(e => e.SeasonNumber)
                .HasComment("The season number")
                .HasColumnName("season_number");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasComment("The season title")
                .HasColumnName("title");
            entity.Property(e => e.TvShowId)
                .HasComment("The TV show that this season belongs to")
                .HasColumnName("tv_show_id");

            entity.HasOne(d => d.TvShow).WithMany(p => p.Seasons)
                .HasForeignKey(d => d.TvShowId)
                .HasConstraintName("fk_season_tv_show_id");
        });

        modelBuilder.Entity<TvShow>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tv_show_pkey");

            entity.ToTable("tv_show");

            entity.HasIndex(e => e.Title, "idx_tv_show_title").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("Primary unique identifier")
                .HasColumnName("id");
            entity.Property(e => e.AvailableGlobally)
                .HasComment("A flag that indicates if this title is available outside US")
                .HasColumnName("available_globally");
            entity.Property(e => e.CreatedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was created")
                .HasColumnName("created_date");
            entity.Property(e => e.Locale)
                .HasMaxLength(10)
                .HasComment("The original language/region of the TV show")
                .HasColumnName("locale");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.ModifiedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was last modified")
                .HasColumnName("modified_date");
            entity.Property(e => e.OriginalTitle)
                .HasMaxLength(255)
                .HasComment("The TV show title in its original language")
                .HasColumnName("original_title");
            entity.Property(e => e.ReleaseDate)
                .HasComment("Date when this title was released")
                .HasColumnName("release_date");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasComment("The TV show title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<ViewSummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("view_summary_pkey");

            entity.ToTable("view_summary");

            entity.Property(e => e.Id)
                .HasComment("Primary unique identifier")
                .HasColumnName("id");
            entity.Property(e => e.CreatedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was created")
                .HasColumnName("created_date");
            entity.Property(e => e.CumulativeWeeksInTop10)
                .HasComment("The number of cumulative weeks in top 10 list")
                .HasColumnName("cumulative_weeks_in_top10");
            entity.Property(e => e.Duration)
                .HasMaxLength(20)
                .HasComment("The duration of the period this summary refers to")
                .HasColumnName("duration");
            entity.Property(e => e.EndDate)
                .HasComment("The last day of the period this summary refers to")
                .HasColumnName("end_date");
            entity.Property(e => e.HoursViewed)
                .HasComment("The total hours viewed during this period")
                .HasColumnName("hours_viewed");
            entity.Property(e => e.ModifiedDate)
                .HasPrecision(6)
                .HasComment("Date when this record was last modified")
                .HasColumnName("modified_date");
            entity.Property(e => e.MovieId)
                .HasComment("The movie for this weekly summary")
                .HasColumnName("movie_id");
            entity.Property(e => e.SeasonId)
                .HasComment("The season for this weekly summary")
                .HasColumnName("season_id");
            entity.Property(e => e.StartDate)
                .HasComment("The first day of the period this summary refers to")
                .HasColumnName("start_date");
            entity.Property(e => e.ViewRank)
                .HasComment("The rank during this period")
                .HasColumnName("view_rank");
            entity.Property(e => e.Views)
                .HasComment("The number of views during this period")
                .HasColumnName("views");

            entity.HasOne(d => d.Movie).WithMany(p => p.ViewSummaries)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("fk_view_summary_movie_id");

            entity.HasOne(d => d.Season).WithMany(p => p.ViewSummaries)
                .HasForeignKey(d => d.SeasonId)
                .HasConstraintName("fk_view_summary_season_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
