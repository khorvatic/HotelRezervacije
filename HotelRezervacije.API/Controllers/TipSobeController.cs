using HotelRezervacije.Application.DTOs.TipSobe;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class TipSobeController : BaseApiController
    {
        private readonly ITipSobeService _tipSobeService;

        public TipSobeController(ITipSobeService tipSobeService)
        {
            _tipSobeService = tipSobeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipSobeDto>>> GetAll()
        {
            return Ok(await _tipSobeService.GetAllTipSobeAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipSobeDto>> GetById(int id)
        {
            return Ok(await _tipSobeService.GetTipSobeByIdAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TipSobeDto>> Create(CreateTipSobeDto dto)
        {
            var created = await _tipSobeService.CreateTipSobeAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TipSobeDto>> Update(int id, CreateTipSobeDto dto)
        {
            return Ok(await _tipSobeService.UpdateTipSobeAsync(id, dto));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TipSobeDto>> Delete(int id)
        {
            await _tipSobeService.DeleteTipSobeAsync(id);
            return NoContent();
        }
    }
}
