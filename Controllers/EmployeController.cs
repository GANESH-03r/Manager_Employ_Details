using Manger_And_Employee_Details.Data;
using Manger_And_Employee_Details.Models.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;

namespace Manger_And_Employee_Details.Controllers
{
    public class EmployeController : Controller
    {
        private readonly DataContext _Context;

        public EmployeController(DataContext context)
        {
            _Context = context;
        }

        [HttpGet]
        public IActionResult Added()
        {
            PopulateManager();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Added(Employee employe)
        {
            if (ModelState.IsValid)
            {
                await _Context.Employee.AddAsync(employe);
                await _Context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            PopulateManager();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employe = await _Context.Employee.Include(e => e.Manager).ToListAsync();

            return View(employe);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var employee = await _Context.Employee.FindAsync(id);
            PopulateManager();
            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            if (ModelState.IsValid)
            {
                _Context.Update(employee);
                await _Context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            PopulateManager();
            return View();
        }

        private void PopulateManager()
        {
            ViewBag.Manager = _Context.Manager.Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = m.Name
            }).ToList();
        }

        public async Task<IActionResult> Remove(int id)
        {
            var employee = await _Context.Employee.FindAsync(id);
            if (employee != null)
            {
                _Context.Remove(employee);
                await _Context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(employee);
        }
    }
}
