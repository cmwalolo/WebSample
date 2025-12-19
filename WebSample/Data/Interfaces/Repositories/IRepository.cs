using WebSample.Models.Entities;

namespace WebSample.Data.Interfaces.Repositories
{
    public interface IRepository<T> where T : IDataObject
    {
        Task<T?> GetByIdAsync(int id);
    }
}