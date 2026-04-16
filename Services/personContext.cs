using CrudMe.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudMe.Services
{
    public class personContext:DbContext
    {
        public personContext(DbContextOptions<personContext> options):base(options)
        {

        }
       public  DbSet<Person> PersonTb { get; set; }
    }
}
