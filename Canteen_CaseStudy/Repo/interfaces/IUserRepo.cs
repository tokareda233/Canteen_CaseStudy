using Canteen_CaseStudy.Models;

namespace Canteen_CaseStudy.Repo.interfaces
{
    public interface IUserRepo
    {
        public List<User> GetAll();
        public User GetById(int id);
        public void Edit(User user);
        public void Delete(int id);
        public void Add(User user);

    }
}
