using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalPantryCrud.Data.Contexts
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

        public DbSet<PantryItem> PantryItems { get; set; }
    }
}