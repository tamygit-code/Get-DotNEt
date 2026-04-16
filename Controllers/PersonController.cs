using CrudMe.Models;
using CrudMe.Services;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;

namespace CrudMe.Controllers
{
    public class PersonController : Controller
    {
        private readonly personContext _con;
        public PersonController(personContext con)
        {
            _con = con;
        }

        

        public IActionResult Create()
        {
            return View();
        }
        public string Save(Person per)
        {
            _con.PersonTb.Add(per);
            _con.SaveChanges();
            return "data added to the database";
        }
        public  IActionResult Read()
        {
            List<Person> li=_con.PersonTb.ToList();

            return View(li);
        } 
        public IActionResult Details(int id)
        {
            List<Person> li=_con.PersonTb.ToList(); 
            Person per=li.Where(item=>item.Id==id).FirstOrDefault();
            return View(per);    
        }
        public string Delete(int id)
        {
           var per = _con.PersonTb.Where(item => item.Id == id).FirstOrDefault();
           _con.PersonTb.Remove(per);
            _con.SaveChanges();
            return "Person Removed";

        }
        public IActionResult Edit(Person per)
        {
            var po=_con.PersonTb.Where(options=>options.Id==per.Id).FirstOrDefault();
            return View(po);
        }
        public IActionResult Update(Person per)
        {
           var oldpo= _con.PersonTb.Where(op => op.Id == per.Id).FirstOrDefault();
            oldpo.Name=per.Name;
            oldpo.Age=per.Age;
            _con.PersonTb.Update(oldpo);
            _con.SaveChanges();
            return RedirectToAction("Read");
        }
    }
}
