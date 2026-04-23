using Canteen_CaseStudy.Models;
using Canteen_CaseStudy.Repo.interfaces;
using Canteen_CaseStudy.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_CaseStudy.Controllers
{
    public class StaffController : Controller
    {
        private readonly IStaffRepo _repo;
        private readonly IUserRepo _userrepo;
        public StaffController(IStaffRepo staffRepo, IUserRepo userRepo)
        {
            _repo = staffRepo;
            _userrepo = userRepo;
        }
        public IActionResult Index()
        {
            var l = _repo.GetAll();

            return View(l);
        }

        public IActionResult Add()
        {
            var vm = new StaffVm
            {
                users = _userrepo.GetAll().Where(o=>o.role=="Admin").ToList(),
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(StaffVm vm)
        {
            var s = new Staff
            {
                name=vm.name,
                UserId =vm.userid,
                jobtitle=vm.jobTitle,
                phone=vm.phone,
                status=vm.status ,
              

             
            };
            _repo.Add(s);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) { 
            _repo.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id) { 
        
            var s=_repo.GetById(id);
            var vm = new StaffVm
            {
                name=s.name,
                jobTitle=s.jobtitle,
                phone=s.phone,
                status=s.status,
                staffid=s.staffid,
                userid=s.UserId,
                users = _userrepo.GetAll().Where(o => o.role == "Admin").ToList()

            };
            return View(vm);
        
        }
        [HttpPost]
        public IActionResult Edit(StaffVm vm) {
            var s = new Staff
            {
                name = vm.name,
                UserId = vm.userid,
                jobtitle = vm.jobTitle,
                phone = vm.phone,
                status = vm.status,
                staffid = vm.staffid,

            };
            _repo.Update(s);
            return RedirectToAction("Index");
        }

    }
}
