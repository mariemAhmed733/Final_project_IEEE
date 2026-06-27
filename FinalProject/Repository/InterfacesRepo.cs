using FinalProject.Model;
namespace FinalProject.Interfaces
{
    public interface InterfacesRepo<T> where T : class
    {
        List<T> GetAll();
        T GetById (Guid id);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
