using HotelRezervacije.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace HotelRezervacije.API.Controllers
{
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected ActionResult HandleException(Exception ex) => ex switch
        {
            NotFoundException => NotFound(new { message = ex.Message }),
            FormatException => StatusCode(403, new { message = ex.Message }),
            BusinessRuleException => BadRequest(new { message = ex.Message }),
            UnauthorizedException => StatusCode(401, new {message =  ex.Message}),
            _ => StatusCode(500, new { message = "Doslo je do neocekivane greske" })
        };

    }
}
