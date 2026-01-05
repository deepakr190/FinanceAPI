using FinanceCore.Data;
using FinanceCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinanceCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrenciesController : ControllerBase
    {
        private readonly CurrencyRepository _repo;

        public CurrenciesController(CurrencyRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.GetAllAsync(GetUserId());
            return Ok(data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(GetUserId(), id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CurrencyDto dto)
        {
            dto.UserId = GetUserId();
            await _repo.CreateAsync(dto);
            return Ok();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, CurrencyDto dto)
        {
            dto.Id = id;
            dto.UserId = GetUserId();
            await _repo.UpdateAsync(dto);
            return NoContent();
        }

        [HttpPut("{id:guid}/set-base")]
        public async Task<IActionResult> SetBase(Guid id)
        {
            await _repo.SetBaseAsync(GetUserId(), id);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.DeleteAsync(GetUserId(), id);
            return NoContent();
        }

        private Guid GetUserId()
        {
            // Replace with JWT claim later
            return Guid.Parse("00000000-0000-0000-0000-000000000001");
        }
    }
}
