using EF4_Elvin_HW.Context;
using EF4_Elvin_HW.Models.Abstract;
using EF4_Elvin_HW.Repositories.Abstract;

namespace EF4_Elvin_HW.Repositories.Concrete;

public class BaseRepository<T> : IRepository<T> where T : BaseModel
{
    private readonly DatabaseContext _context;
    public BaseRepository(DatabaseContext context) => _context = context;


    public void Add(T? item)
    {
        _context.Set<T>().Add(item);
    }

    public void Delete(T? item)
    {
        _context.Set<T>().Remove(item);
    }

    public IQueryable<T>? GetAll()
    {
        return _context.Set<T>();
    }

    public T? GetByID(Guid id)
    {
        return _context.Set<T>().FirstOrDefault(x => x.ID == id);
    }

    public void Update(T? item)
    {
        _context.Set<T>().Update(item);
    }
}
