namespace Podcast.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IPodcastRepository Podcast {  get; }
        IEpisodeRepository Episode { get; }
        Task<int> SaveChangesAsync();
    }
}
