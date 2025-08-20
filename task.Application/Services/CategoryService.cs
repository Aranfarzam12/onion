using task.Domain.Interfaces;
using task.Domain.Models;

namespace task.Application.Services
{
    public class CategoryService
    {
        private readonly ICategoriesRepositories _categoryrepository;

        public CategoryService(ICategoriesRepositories categoryRepositories)
        {
            _categoryrepository = categoryRepositories;
        }

        public IEnumerable<Categories> GetAll()
        {
            return _categoryrepository.GetAll();
        }

        public Categories GetById(int id)
        {
            return _categoryrepository.GetById(id);
        }

        public void Add(Categories cate)
        {
            _categoryrepository.Add(cate);
        }

        public void Update(Categories cate)
        {
            _categoryrepository.Update(cate);
        }

        public void Delete(int id)
        {
            _categoryrepository.Delete(id);
        }

        public void Save()
        {
            _categoryrepository.Save();
        }
    }
}
