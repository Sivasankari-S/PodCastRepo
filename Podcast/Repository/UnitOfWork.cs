using Podcast.Data;
using Podcast.Repository.IRepository;

namespace Podcast.Repository
{
    public class UnitOfWork : IUnitOfWork

    {
        private readonly AppDbContext _context;
        public IPodcastRepository Podcast {  get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Podcast = new PodcastRepository(context);
        }
        public void Dispose()
        {
            
        }

        public Task<int> SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
