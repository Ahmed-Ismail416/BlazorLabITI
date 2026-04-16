namespace Day1.Services.Interfaces
{
    public interface IService<T>
    {
        List<T> GetAll();
        T? GetProduct(int id);
        bool Edit(T model);
    }
}
