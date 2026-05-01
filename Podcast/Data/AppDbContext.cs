using Microsoft.EntityFrameworkCore;
using Podcast.Modals;

namespace Podcast.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PodcastModal> Podcast {  get; set; }
        public DbSet<EpisodeModal> Episodes { get; set; }
    }
}
