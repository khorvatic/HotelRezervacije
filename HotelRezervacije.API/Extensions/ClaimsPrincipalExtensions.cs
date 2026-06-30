using System.Security.Claims;

namespace HotelRezervacije.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetKorisnikId(this ClaimsPrincipal user)
        {
            return int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
    }
}
