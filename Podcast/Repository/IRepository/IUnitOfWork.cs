namespace Podcast.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IPodcastRepository Podcast {  get; }
        Task<int> SaveChangesAsync();
    }
}
