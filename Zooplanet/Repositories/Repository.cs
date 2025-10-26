using Zooplanet.Models.Entities;

namespace Zooplanet.Repositories
{
    public class Repository<T> where T : class
    {
        public AnimalesContext context { get; }
        public Repository(AnimalesContext context)
        {
            this.context = context;
        }

        public IEnumerable<T> GetAll()
        {
            return context.Set<T>();
        }
        public T? Get(object id)
        {
            return context.Find<T>(id);
        }
        public void Insert(T entity)
        {
            context.Add(entity);
            context.SaveChanges();
        }
        public void Update(T entity)
        {
            context.Update(entity);
            context.SaveChanges();
        }
        public void Delete(object id)
        {
            T? entity = Get(id);
            if (entity is not null)
            {
                context.Remove(entity);
                context.SaveChanges();
            }
        }
    }
}
