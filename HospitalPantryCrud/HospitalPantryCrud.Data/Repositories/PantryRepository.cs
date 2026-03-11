using HospitalPantryCrud.Bussiness.Interfaces.IRepositories;
using HospitalPantryCrud.Data.Contexts;
using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Entities;

namespace HospitalPantryCrud.Data.Repositories
{
    public class PantryRepository : IPantryRepository
    {
        private readonly HospitalContext _context;
        public PantryRepository(HospitalContext context) => _context = context;

        public void Create(PantryItem item) { _context.PantryItems.Add(item); _context.SaveChanges(); }
        public void Update(PantryItem item) { _context.PantryItems.Update(item); _context.SaveChanges(); }
        public PantryItem FindById(int id) => _context.PantryItems.FirstOrDefault(p => p.ItemId == id);
        public List<PantryItem> FindAll() => _context.PantryItems.ToList();
        public List<PantryItem> FindByDescription(string desc) => _context.PantryItems.Where(p => p.ItemDescription.Contains(desc)).ToList();
    }
}