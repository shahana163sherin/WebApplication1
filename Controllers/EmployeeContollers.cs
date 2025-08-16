using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeContollers : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Abcde", Department = "HR", Salary = 30000 },
            new Employee { Id = 2,Name = "Shahana", Department = "MD", Salary = 300050 },
            new Employee { Id = 3, Name = "John", Department = "HR", Salary = 50000 },
            new Employee { Id = 4, Name = "Jane", Department = "IT", Salary = 60000 }

        };
        private static int newid = 5;
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            return employees;
        }
        [HttpPost]
        public ActionResult<Employee> Create(Employee emp)
        {
            emp.Id = newid++;
            employees.Add(emp);
            return CreatedAtAction(nameof(GetAll), new { id = emp.Id,name=emp.Name,department=emp.Department,
            salary=emp.Salary});
        }
        [HttpPut("{id}")]
        public ActionResult<IEnumerable<Employee>> Update(int id,Employee updemp)
        {
            var upd = employees.FirstOrDefault(e => e.Id == id);
            if(upd == null)
            {
                return NotFound();
            }
            
               upd.Name=updemp.Name;
                upd.Salary = updemp.Salary;
                upd.Department = updemp.Department;
            return Ok(upd);
            
        }
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var del = employees.FirstOrDefault(d => d.Id == id);
            if(del == null)
            {
                return NotFound();
            }
            employees.Remove(del);
            return NoContent();
        }
        [HttpGet("{id}")]
        public ActionResult <Employee> GetById(int id)
        {
            var empn = employees.FirstOrDefault(e => e.Id == id);
            if(empn == null)
            {
                return NotFound();
            }
            return empn;
        }
       
        


    }
}
