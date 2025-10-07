using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Connect_to_datebase.Model;
using Microsoft.EntityFrameworkCore;

namespace Connect_to_datebase.Models
{
    internal class DbConstantApp : DbContext
    {
        public DbConstantApp(){}
        public DbConstantApp(DbContextOptions options) : base(options) {}
        public virtual DbSet<students> student { get; set;}
        public virtual DbSet<competences> competence { get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=DESKTOP-K5NGEGR;Initial Catalog=student_system;Integrated Security=True;Trust Server Certificate=True");
            }
        }

    }
}
