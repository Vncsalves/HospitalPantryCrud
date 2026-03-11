using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Entities;

namespace HospitalPantryCrud.Bussiness.Interfaces.IRepositories
{
    public interface IPantryRepository
    {
        void Create(PantryItem item);
        void Update(PantryItem item);
        PantryItem FindById(int id);
        List<PantryItem> FindAll();
        List<PantryItem> FindByDescription(string description);
    }
}