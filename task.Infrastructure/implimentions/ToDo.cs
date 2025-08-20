using task.Domain.Interfaces;
using task.Domain.Models;

namespace task.Infrastructure.implimentions
{
    public class ToDo : IToDosRepositories
    {
        private readonly datacontext _context;

        public ToDo(datacontext context)
        {
            _context = context;
        }

        public IEnumerable<ToDos> GetAll()
        {
            return _context.TodoS.ToList();
        }

        public ToDos GetById(int id)
        {
            return _context.TodoS.Find(id);
        }

        public void Add(ToDos tod)
        {
            _context.TodoS.Add(tod);
        }

        public void Update(ToDos tod)
        {
            _context.TodoS.Update(tod);
        }

        public void Delete(int id)
        {
            var chech = _context.TodoS.Find(id);

            if (chech != null)
            {
                _context.TodoS.Remove(chech);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
