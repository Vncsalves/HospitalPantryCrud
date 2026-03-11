using HospitalPantryCrud.Bussiness.DTOs;
using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPantryCrud.HospitalPantryCrud.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PantryController : ControllerBase
    {
        private readonly IPantryService _service;

        public PantryController(IPantryService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddItem([FromBody] PantryItemDTO dto)
        {
            try
            {
                int id = _service.AddItem(dto);
                return StatusCode(201, new { Message = "Item added to inventory successfully", Id = id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("remove-stock/{id}")]
        public IActionResult RemoveStock(int id, [FromQuery] int quantity)
        {
            try
            {
                _service.RemoveStock(id, quantity);
                return Ok(new { Message = "Stock removed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_service.FindAll());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("search")]
        public IActionResult GetByDescription([FromQuery] string description)
        {
            try
            {
                return Ok(_service.FindByDescription(description));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
