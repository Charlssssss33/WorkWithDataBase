using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace workingwithdb.Models
{
public class Products
{
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
    }

}


