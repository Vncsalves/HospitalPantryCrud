using HospitalPantryCrud.Bussiness.DTOs;
using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Entities;

namespace HospitalPantryCrud.HospitalPantryCrud.Bussiness.Interfaces.IServices
{
    public interface IPantryService
    {
       public int AddItem(PantryItemDTO dto);
       public void RemoveStock(int id, int quantityToRemove);
       public List<PantryItem> FindAll();
       public List<PantryItem> FindByDescription(string description);
    }
}
