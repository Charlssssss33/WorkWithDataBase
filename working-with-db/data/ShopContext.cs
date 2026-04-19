using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using workingwithdb.Models;

namespace workingwithdb.data
{
  public class ShopContext : DbContext
  {  public DbSet<Products> Products { get; set; }
     public DbSet<Category> Categories { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
         optionsBuilder.UseNpgsql("Host=localhost;Port=5432;UserName=postgres;password=root;DataBase=p511_db");
  }
  }
}
