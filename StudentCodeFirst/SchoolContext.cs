using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace StudentCodeFirst
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base("SchoolDB")
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}
