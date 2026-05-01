using Podcast.Data;
using Podcast.Repository.IRepository;

namespace Podcast.Repository
{
    public class UnitOfWork : IUnitOfWork

    {
        private readonly AppDbContext _context;
        public IPodcastRepository Podcast {  get; }
        public IEpisodeRepository Episode { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Podcast = new PodcastRepository(context);
            Episode = new EpisodeRepository(context);
        }
        public void Dispose()
        {
            
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
