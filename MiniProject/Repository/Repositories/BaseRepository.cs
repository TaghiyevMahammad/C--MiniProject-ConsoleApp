using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private static int _id = 0;
        private readonly List<T> _entities;

        public BaseRepository(List<T> entities)
        {
            _entities = entities;
        }

        public void Create(T entity)
        {
            _id++;
            entity.Id = _id;
            entity.CreatedDate = DateTime.Now;
            _entities.Add(entity);
        }

        public void Delete(T entity)
        {
            _entities.Remove(entity);
        }

        public T? GetById(int id)
        {
            return _entities.FirstOrDefault(e => e.Id == id);
        }

        public List<T> GetAll()
        {
            return _entities;
        }
    }
}