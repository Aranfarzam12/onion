using task.Domain.Models;

namespace task.Domain.Interfaces
{
    public interface IToDosRepositories
    {
        IEnumerable<ToDos> GetAll();
        ToDos GetById(int id);
        void Add(ToDos user);
        void Update(ToDos user);
        void Delete(int id);
        void Save();
    }
}
