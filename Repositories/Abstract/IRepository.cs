using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Repositories.Abstract;

public interface IRepository<T> where T : BaseModel
{
    IQueryable<T>? GetAll();
    T? GetByID(Guid id);


    void Add(T? item);
    void Update(T? item);
    void Delete(T? item);
}
