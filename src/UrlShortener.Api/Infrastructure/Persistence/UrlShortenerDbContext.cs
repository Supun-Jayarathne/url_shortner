using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Features.Links;

namespace UrlShortener.Api.Infrastructure.Persistence;

public class UrlShortenerDbContext : DbContext
{
    public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShortLink> ShortLinks => Set<ShortLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortLink>(entity =>
        {
            entity.HasKey(e => e.ShortCode);
            
            // Explicitly define the sharding column
            entity.Property(e => e.ShortCodeHash).IsRequired();
            
            // Map the table to the public schema explicitly if needed
            entity.ToTable("short_links");
        });

        base.OnModelCreating(modelBuilder);
    }
}
