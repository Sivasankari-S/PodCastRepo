using Microsoft.EntityFrameworkCore;
using Podcast.Data;
using Podcast.Modals;
using Podcast.Repository.IRepository;

namespace Podcast.Repository
{
    public class PodcastRepository : GenericRepository<PodcastModal>, IPodcastRepository
    {
        public PodcastRepository(AppDbContext context) : base(context)
        {
        }
    }
}