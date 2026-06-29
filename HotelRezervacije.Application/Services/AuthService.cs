using HotelRezervacije.Application.DTOs.Auth;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IKorisnikRepository _korisnikRepository;
        private readonly IPasswordHasher<Korisnik> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(IKorisnikRepository korisnikRepository, IPasswordHasher<Korisnik> passwordHasher, IConfiguration configuration)
        {
            _korisnikRepository = korisnikRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var korisnik = await _korisnikRepository.GetByEmailWithRolesAsync(loginDto.Email);
            if (korisnik == null) throw new UnauthorizedException("Pogresan email ili lozinka");

            var lozinka = _passwordHasher.VerifyHashedPassword(korisnik, korisnik.LozinkaHash, loginDto.Lozinka);
            if (lozinka == PasswordVerificationResult.Failed) throw new UnauthorizedException("Pogresan email ili lozinka");

            var token = GenerirajToken(korisnik);

            return token;
        }

        private AuthResponseDto GenerirajToken(Korisnik korisnik)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
                new Claim(ClaimTypes.Email, korisnik.Email)
            };

            foreach (var korisnikUloga in korisnik.KorisnikUloge)
            {
                claims.Add(new Claim(ClaimTypes.Role, korisnikUloga.Uloga.Naziv));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiresInMinutes = int.Parse(_configuration["Jwt:ExpiresInMinutes"]);
            var expires = DateTime.UtcNow.AddMinutes(expiresInMinutes);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: credentials
                );

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Istice = expires
            };
        }
    }
}
