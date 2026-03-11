using HospitalPantryCrud.Bussiness.DTOs;
using HospitalPantryCrud.Bussiness.Interfaces.IRepositories;
using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Entities;
using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Interfaces.IServices;

namespace HospitalPantryCrud.Bussiness.Services
{
    public class PantryService : IPantryService
    {
        private readonly IPantryRepository _repo;

        public PantryService(IPantryRepository repo)
        {
            _repo = repo;
        }

        public int AddItem(PantryItemDTO dto)
        {
            if (dto.ItemQuantity < 0) throw new Exception("Cannot add items with a negative quantity.");

            var item = new PantryItem
            {
                ItemName = dto.ItemName,
                ItemDescription = dto.ItemDescription,
                ItemQuantity = dto.ItemQuantity
            };

            _repo.Create(item);
            return item.ItemId;
        }

        public void RemoveStock(int id, int quantityToRemove)
        {
            var item = _repo.FindById(id);
            if (item == null) throw new Exception("Item not found.");

            var finalQuantity = item.ItemQuantity - quantityToRemove;
            if (finalQuantity < 0) throw new Exception("Negative stock not allowed.");

            item.ItemQuantity = finalQuantity;
            _repo.Update(item);
        }

        public List<PantryItem> FindAll() => _repo.FindAll();
        public List<PantryItem> FindByDescription(string desc) => _repo.FindByDescription(desc);
    }
}