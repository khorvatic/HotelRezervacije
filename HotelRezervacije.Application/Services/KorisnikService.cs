using HotelRezervacije.Application.DTOs.Korisnik;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class KorisnikService : IKorisnikService
    {
        private readonly IPasswordHasher<Korisnik> _passwordHasher;
        private readonly IKorisnikRepository _korisnikRepository;
        private readonly IUlogaRepository _ulogaRepository;

        public KorisnikService(IPasswordHasher<Korisnik> passwordHasher, IKorisnikRepository korisnikRepository, IUlogaRepository ulogarepository)
        {
            _passwordHasher = passwordHasher;
            _korisnikRepository = korisnikRepository;
            _ulogaRepository = ulogarepository;
        }

        public async Task<KorisnikDto> RegisterAsync(CreateKorisnikDto korisnikDto)
        {
            var postojeci = await _korisnikRepository.GetByEmailAsync(korisnikDto.Email);
            if (postojeci != null) throw new BusinessRuleException("Korisnik s tim email-om vec postoji.");

            var ulogaKorisnik = await _ulogaRepository.GetByNazivAsync("Korisnik");
            if (ulogaKorisnik == null) throw new BusinessRuleException("Uloga 'Korisnik' nije definirana u bazi.");

            var korisnik = new Korisnik
            {
                Ime = korisnikDto.Ime,
                Prezime = korisnikDto.Prezime,
                Email = korisnikDto.Email,
                DatumRegistracije = DateOnly.FromDateTime(DateTime.Now),
                KorisnikUloge = new List<KorisnikUloga>
                {
                    new KorisnikUloga { Uloga = ulogaKorisnik }
                }
            };

            korisnik.LozinkaHash = _passwordHasher.HashPassword(korisnik, korisnikDto.Lozinka);

            await _korisnikRepository.AddAsync(korisnik);
            await _korisnikRepository.SaveChangesAsync();
            
            return new KorisnikDto
            {
                Id = korisnik.Id,
                Ime = korisnik.Ime,
                Prezime = korisnik.Prezime,
                Email = korisnik.Email,
                DatumRegistracije = korisnik.DatumRegistracije
            };
        }

        public async Task<KorisnikDto> GetByIdAsync(int id)
        {
            var korisnik = await _korisnikRepository.GetByIdAsync(id);
            if (korisnik == null) throw new NotFoundException("Korisnik ne postoji.");

            return new KorisnikDto
            {
                Id = korisnik.Id,
                Ime = korisnik.Ime,
                Prezime = korisnik.Prezime,
                Email = korisnik.Email,
                DatumRegistracije = korisnik.DatumRegistracije
            };
        }

        public async Task<KorisnikDto> UpdateAsync(int id, UpdateKorisnikDto korisnikDto, int trazeniKorisnikId)
        {
            if (id != trazeniKorisnikId) throw new ForbiddenException("Ne mozete azurirati podatke drugog korisnika.");

            var korisnik = await _korisnikRepository.GetByIdAsync(id);
            if (korisnik == null) throw new NotFoundException("Korisnik ne postoji.");

            korisnik.Ime = korisnikDto.Ime;
            korisnik.Prezime = korisnikDto.Prezime;
            korisnik.Email = korisnikDto.Email;

            _korisnikRepository.Update(korisnik);
            await _korisnikRepository.SaveChangesAsync();
            
            return new KorisnikDto
            {
                Id = korisnik.Id,
                Ime = korisnik.Ime,
                Prezime = korisnik.Prezime,
                Email = korisnik.Email,
                DatumRegistracije = korisnik.DatumRegistracije
            };
        }
    }
}
