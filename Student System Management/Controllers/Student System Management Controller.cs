using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Student_System_Management.Data;
using Student_System_Management.Models;
using Student_System_Management.Models.Entities;


namespace Student_System_Management.Controllers 
{
    public class Student_System_Management_Controller : Controller
    {
        private readonly ApplicationDbContext _context;
        public Student_System_Management_Controller(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
       public IActionResult Admin()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Admin(Admin model) 
        {
            if (ModelState.IsValid)
            {
                var admin = new Admin
                {
                    Name = model.Name,
                    Password = model.Password,
                    Email = model.Email,
                    Phone = model.Phone,
                    IsCompleted = model.IsCompleted,
                    CreatedAt = model.CreatedAt
                };

               _context.Admin.Add(admin);
                _context.SaveChanges();

                return RedirectToAction("Admin");
            }

            return View(model);
        }

        [HttpGet]

        public IActionResult User()
        {
            return View();
        }

        [HttpPost]
        public IActionResult User(User model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    Name = model.Name,
                    Password = model.Password,
                    IsCompleted = model.IsCompleted,
                    CreatedAt = model.CreatedAt
                };
                _context.User.Add(user);
                _context.SaveChanges();
                return RedirectToAction("User");
            }
            return View(model);
        }


    }
}

