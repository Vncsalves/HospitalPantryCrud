using System.ComponentModel.DataAnnotations;

namespace HospitalPantryCrud.HospitalPantryCrud.Bussiness.Entities
{
    public class PantryItem
    {
        [Key]
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public int ItemQuantity { get; set; }
    }
}
