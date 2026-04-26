using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodosController : Controller
    {
        private readonly TodoDbContext context;
        public TodosController(TodoDbContext todoDbContext)
        {
            context = todoDbContext;
        }
        public IActionResult Todos()
        {

            var todos = context.Todos.ToList();
            
            var Count = todos.Count;
            ViewBag.Count = Count;
            return View(todos);
        }
        public IActionResult AddEdit(int? id)
        {
            if(id != null)
            {
                var todo = context.Todos.SingleOrDefault(t=> t.Id == id);
                return View(todo);
            }
            return View();
        }
        public IActionResult AddEditTodoSubmit(Todo todo)
        {
            if(todo.Id == 0)
            { 
                context.Todos.Add(todo);
            }
            else
            {
                context.Todos.Update(todo);
            }
            
            context.SaveChanges();
            return RedirectToAction("Todos");
        }
        public IActionResult DeleteEdit(int id)
        {
            var todo = context.Todos.SingleOrDefault(t=>t.Id == id);
            if(todo != null)
            {
                context.Todos.Remove(todo);
                context.SaveChanges();    
            }
            if (!context.Todos.Any())
            {
                context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Todos', RESEED, 0)");
            }
            return RedirectToAction("Todos");
        }
    }
}
