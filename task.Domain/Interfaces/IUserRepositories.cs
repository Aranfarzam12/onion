using task.Domain.Models;

namespace task.Domain.Interfaces
{
    public interface IUserRepositories
    {
        IEnumerable<Users> GetAll();
        Users GetById(int id);
        void Add(Users user);
        void Update(Users user);
        void Delete(int id);
        void Save();
        
    }
}
