namespace VirtualBank.Interfaces
{
    interface IRepository<T>
    {
        void Create(T entity);
        List<T> Get();
        T? GetOne(string id);
        void Update(T entity);
        void Delete(string id);
    }
}