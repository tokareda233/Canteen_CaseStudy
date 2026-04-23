using Canteen_CaseStudy.Data;
using Canteen_CaseStudy.Models;
using Canteen_CaseStudy.Repo.interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_CaseStudy.Repo.implementation
{
    public class StaffRepo : IStaffRepo
    {
        private readonly AppDbContext _context;
        public StaffRepo(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Staff staff)
        {_context.Staffs.Add(staff); 
        _context.SaveChanges();
        }


        public void Delete(int id)
        {
            var l = _context.Staffs.Find(id);

            _context.Staffs.Remove(l);
            _context.SaveChanges();
        }

        public List<Staff> GetAll()=>_context.Staffs.Include(a=>a.User).Include(a=>a.orders).ToList();


        public Staff GetById(int id)
        {
            return _context.Staffs.Include(o => o.User).Include(a => a.orders).FirstOrDefault(a=>a.staffid==id);

        }

        public void Update(Staff staff)
        {
           _context.Staffs.Update(staff);
            _context.SaveChanges();
        }
    }
}
