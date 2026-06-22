using EntityFramework.Data;
using EntityFramework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Controllers
{
  
    public class LearnController : Controller
    {
        
        public IActionResult Index()
        {

            List<Learn> students = new List<Learn>() {
        
            new Learn() { Id = 1, Name = "Ali" },
            new Learn() { Id = 2, Name = "Ahmet" },
           

        };


            return View(students);
        }
    }
}
