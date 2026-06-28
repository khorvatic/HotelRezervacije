using HotelRezervacije.Application.DTOs.Soba;
using HotelRezervacije.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [Route("api/[controller]")]
    public class SobaController : BaseApiController
    {
        private readonly ISobaService _sobaService;

        public SobaController(ISobaService sobaService)
        {
            _sobaService = sobaService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SobaDto>> GetById(int id)
        {
            try
            {
                return Ok(await _sobaService.GetSobaByIdAsync(id));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<ActionResult<IEnumerable<SobaDto>>> GetByHotel(int hotelId)
        {
            try
            {
                return Ok(_sobaService.GetSobeByHotelAsync(hotelId));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpGet("slobodne")]
        public async Task<ActionResult<IEnumerable<SobaDto>>> GetSlobodne([FromQuery] DateOnly datumOd, [FromQuery] DateOnly datumDo)
        {
            if (datumDo < datumOd)
                return BadRequest(new { message = "DatumOd mora biti prije DatumDo" });

            return Ok(await _sobaService.GetSlobodneSobeAsync(datumOd, datumDo));
        }

        [HttpPost]
        public async Task<ActionResult<SobaDto>> Create(CreateSobaDto dto)
        {
            try
            {
                var created = await _sobaService.CreateSobaAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SobaDto>> Update(int id, CreateSobaDto dto)
        {
            try
            {
                return Ok(await _sobaService.UpdateSobaAsync(id, dto));
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<SobaDto>> Delete(int id)
        {
            try
            {
                await _sobaService.DeleteSobaAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

    }
}
