using HotelRezervacije.Application.DTOs.TipSobe;
using HotelRezervacije.Application.Interfaces;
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
            try
            {
                return Ok(await _tipSobeService.GetTipSobeByIdAsync(id));
            }
            catch (Exception ex) { return HandleException(ex); }
        }

        [HttpPost]
        public async Task<ActionResult<TipSobeDto>> Create(CreateTipSobeDto dto)
        {
            try
            {
                var created = await _tipSobeService.CreateTipSobeAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex) { return HandleException(ex); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TipSobeDto>> Update(int id, CreateTipSobeDto dto)
        {
            try
            {
                return Ok(await _tipSobeService.UpdateTipSobeAsync(id, dto));
            }
            catch (Exception ex) { return HandleException(ex); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<TipSobeDto>> Delete(int id)
        {
            try
            {
                await _tipSobeService.DeleteTipSobeAsync(id);
                return NoContent();

            }
            catch (Exception ex) { return HandleException(ex); }
        }
    }
}
