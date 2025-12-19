using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities;

namespace WebSample.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : IDataObject
    {
        public List<T> Values { get; set; }

        /// <summary>
        /// Fetches an item by its unique identifier.   
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<T?> GetByIdAsync(int id)
        {
            var item = Values.FirstOrDefault(v => v.Id == id);
            return Task.FromResult(item);
        }
    }
}
