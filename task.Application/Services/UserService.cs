using task.Domain.Interfaces;
using task.Domain.Models;

namespace task.Application.Services
{
    public class UserService
    {
        private readonly IUserRepositories _userrepository;

        public UserService(IUserRepositories userRepositories)
        {
            _userrepository = userRepositories;
        }

        public IEnumerable<Users> GetAll()
        {
            return _userrepository.GetAll();
        }

        public Users GetById(int id)
        {
            return _userrepository.GetById(id);
        }

        public void Add(Users user)
        {
            _userrepository.Add(user);
        }

        public void Update(Users user)
        {
            _userrepository.Update(user);
        }

        public void Delete(int id)
        {
            _userrepository.Delete(id);
        }

        public void Save()
        {
            _userrepository.Save();
        }

    }
}
