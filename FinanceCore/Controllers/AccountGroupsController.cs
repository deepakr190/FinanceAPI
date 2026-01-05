using FinanceCore.Data;
using FinanceCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinanceCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountGroupsController : ControllerBase
    {
        private readonly AccountGroupRepository _repo;

        public AccountGroupsController(AccountGroupRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = GetUserId();
            var data = await _repo.GetAllAsync(userId);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AccountGroupDto dto)
        {
            dto.UserId = GetUserId();
            await _repo.CreateAsync(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, AccountGroupDto dto)
        {
            dto.Id = id;
            dto.UserId = GetUserId();
            await _repo.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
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
