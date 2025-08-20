using task.Domain.Models;

namespace task.Domain.Interfaces
{
    public interface ICategoriesRepositories
    {
        IEnumerable<Categories> GetAll();
        Categories GetById(int id);
        void Add(Categories user);
        void Update(Categories user);
        void Delete(int id);
        void Save();
    }
}
