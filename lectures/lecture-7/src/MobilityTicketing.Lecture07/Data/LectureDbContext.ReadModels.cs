using Microsoft.EntityFrameworkCore;

namespace MobilityTicketing.Lecture07.Data;

public partial class LectureDbContext
{
    public DbSet<Snapshot> Snapshots => Set<Snapshot>();

    partial void ConfigureReadModels(ModelBuilder b)
    {
        b.Entity<Snapshot>(e =>
        {
            e.ToTable("snapshots");

            e.HasKey(x => x.Id);

            e.Property(x => x.Id)
                .HasColumnName("snapshot_id");

            e.Property(x => x.FromUtc)
                .HasColumnName("from_utc");

            e.Property(x => x.ToUtc)
                .HasColumnName("to_utc");

            e.Property(x => x.PublishedAtUtc)
                .HasColumnName("published_at_utc");

            e.Property(x => x.RowsJson)
                .HasColumnName("rows")
                .HasColumnType("jsonb");
        });
    }
}