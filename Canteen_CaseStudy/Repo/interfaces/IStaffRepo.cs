using Canteen_CaseStudy.Models;

namespace Canteen_CaseStudy.Repo.interfaces
{
    public interface IStaffRepo
    {
        public List<Staff> GetAll();
        public Staff GetById(int id);
        public void Add(Staff staff);
        public void Update(Staff staff);
        public void Delete(int id);
    }
}
