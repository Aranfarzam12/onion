using task.Domain.Interfaces;
using task.Domain.Models;

namespace task.Application.Services
{
    public class ToDoservice
    {
        private readonly IToDosRepositories _todorepository;

        public ToDoservice(IToDosRepositories todoRepositories)
        {
            _todorepository = todoRepositories;
        }

        public IEnumerable<ToDos> GetAll()
        {
            return _todorepository.GetAll();
        }

        public ToDos GetById(int id)
        {
            return _todorepository.GetById(id);
        }

        public void Add(ToDos todo)
        {
            _todorepository.Add(todo);
        }

        public void Update(ToDos todo)
        {
            _todorepository.Update(todo);
        }

        public void Delete(int id)
        {
            _todorepository.Delete(id);
        }

        public void Save()
        {
            _todorepository.Save();
        }
    }
}
