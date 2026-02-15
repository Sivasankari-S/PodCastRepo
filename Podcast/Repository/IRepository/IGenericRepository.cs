namespace Podcast.Repository.IRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);


    }
}
