using Podcast.Data;
using Podcast.Modals;
using Podcast.Repository;
using Podcast.Repository.IRepository;

namespace Podcast.Repository
{
    public class EpisodeRepository:GenericRepository<EpisodeModal>,IEpisodeRepository
    {
        public EpisodeRepository(AppDbContext context) : base(context) { }
    }
}

