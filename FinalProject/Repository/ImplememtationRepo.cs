using FinalProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using FinalProject.Model;
namespace FinalProject.Repository
{
    public class ImplememtationRepo<T>:InterfacesRepo<T> where T : class
    {
        private readonly SystemContext context;
        private readonly DbSet<T> dbset;
        public ImplememtationRepo(SystemContext context)
        {
            this.context = context;
            dbset = context.Set<T>();
        }
        public List<T> GetAll()
        {
            return dbset.ToList();
        }
        public T GetById(Guid id)
        {
            return dbset.Find(id);
        }
        public void Add(T entity)
        { 
            dbset.Add(entity);
        }
        public void Update(T entity)
        {
            dbset.Update(entity);
        }
        public void Delete(T entity)
        { 
            dbset.Remove(entity); 
        }

    }
}
