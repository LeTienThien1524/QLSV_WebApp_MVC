using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace QLSV_WebApp.Models
{
    public class QLSVContext : DbContext
    {
        public QLSVContext() : base("name=QLSVContext") { }
        public DbSet<SinhVien> SinhViens { get; set; }
    }
}