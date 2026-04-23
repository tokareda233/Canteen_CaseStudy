using Canteen_CaseStudy.Models;
using Canteen_CaseStudy.Repo.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_CaseStudy.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepo userRepo;
        public UserController(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }
        public IActionResult Index()
        {
            var l = userRepo.GetAll();
            return View(l);
        }

        public IActionResult Add()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Add(User user)
        {
            userRepo.Add(user);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) { 
            userRepo.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id) {
            return View();
        }

        public IActionResult Edit(User user) { 
        
             userRepo.Edit(user);
            return RedirectToAction("Index");
        
        }
    }
}
