using Microsoft.AspNetCore.Mvc;
using Manger_And_Employee_Details.Data;
using Manger_And_Employee_Details.Models.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Manger_And_Employee_Details.Controllers
{
    public class ManagerController : Controller
    {
        private readonly DataContext dataContext;

        public ManagerController(DataContext dataContext)
        {
            this.dataContext = dataContext;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Manager manager)
        {
            if (ModelState.IsValid)
            {
                await dataContext.Manager.AddAsync(manager);
                await dataContext.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var manager = await dataContext.Manager.ToListAsync();
            return View(manager);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var num = await dataContext.Manager.FindAsync(id);

            return View(num);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Manager manager)
        {

            if (ModelState.IsValid)
            {
                dataContext.Update(manager);
                await dataContext.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View();
}


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var manager = dataContext.Manager.FirstOrDefault(x => x.Id == id);
            if (manager != null)
            {
                dataContext.Remove(manager);
                await dataContext.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View(manager);
        }
    }
}
