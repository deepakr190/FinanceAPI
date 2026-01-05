using FinanceCore.Data;
using FinanceCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinanceCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LedgerAccountsController : ControllerBase
    {
        private readonly LedgerAccountRepository _repo;

        public LedgerAccountsController(LedgerAccountRepository repo)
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
        public async Task<IActionResult> Create(LedgerAccountDto dto)
        {
            dto.UserId = GetUserId();
            await _repo.CreateAsync(dto);
            return Ok();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, LedgerAccountDto dto)
        {
            dto.Id = id;
            dto.UserId = GetUserId();
            await _repo.UpdateAsync(dto);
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
            // Replace with JWT claims later
            return Guid.Parse("00000000-0000-0000-0000-000000000001");
        }
    }
}
