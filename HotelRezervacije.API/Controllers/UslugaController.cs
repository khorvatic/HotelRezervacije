using HotelRezervacije.Application.DTOs.Usluga;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class UslugaController : BaseApiController
    {
        private readonly IUslugaService _uslugaService;

        public UslugaController(IUslugaService uslugaService)
        {
            _uslugaService = uslugaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UslugaDto>>> GetAll()
        {
            return Ok(await _uslugaService.GetAllUslugeAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UslugaDto>> GetById(int id)
        {
            return Ok(await _uslugaService.GetUslugaByIdAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UslugaDto>> Create(CreateUslugaDto dto)
        {
            var created = await _uslugaService.CreateUslugaAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UslugaDto>> Update(int id, CreateUslugaDto dto)
        {
            return Ok(await _uslugaService.UpdateUslugaAsync(id, dto));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UslugaDto>> Delete(int id)
        {
            await _uslugaService.DeleteUslugaAsync(id);
            return NoContent();
        }
    }
}
