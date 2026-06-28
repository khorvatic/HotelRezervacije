using HotelRezervacije.Application.DTOs.Usluga;
using HotelRezervacije.Application.Interfaces;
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
            try
            {
                return Ok(await _uslugaService.GetUslugaByIdAsync(id));
            }
            catch (Exception ex) { return HandleException(ex); }
        }

        [HttpPost]
        public async Task<ActionResult<UslugaDto>> Create(CreateUslugaDto dto)
        {
            try
            {
                var created = await _uslugaService.CreateUslugaAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex) { return HandleException(ex); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UslugaDto>> Update(int id, CreateUslugaDto dto)
        {
            try
            {
                return Ok(await _uslugaService.UpdateUslugaAsync(id, dto));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<UslugaDto>> Delete(int id)
        {
            try
            {
                await _uslugaService.DeleteUslugaAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
