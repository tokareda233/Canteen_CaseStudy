using Canteen_CaseStudy.Data;
using Canteen_CaseStudy.Models;
using Canteen_CaseStudy.Repo.interfaces;

namespace Canteen_CaseStudy.Repo.implementation
{
    public class UserRepo : IUserRepo
    {
        private readonly AppDbContext _context;
        public UserRepo(AppDbContext context)
        {
            _context = context;
        }
        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var u=_context.Users.Find(id);
            _context.Users.Remove(u);
            _context.SaveChanges();
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User GetById(int id)
        {
           return _context.Users.Find(id);
        }

        public void Edit(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
    }
}
