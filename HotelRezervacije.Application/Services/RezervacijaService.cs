using HotelRezervacije.Application.DTOs.Rezervacija;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class RezervacijaService : IRezervacijaService
    {
        private readonly IRezervacijaRepository _rezervacijaRepository;
        private readonly ISobaRepository _sobaRepository;
        private readonly IGenericRepository<Placanje> _placanjeRepository;
        private readonly IKorisnikRepository _korisnikRepository;

        public RezervacijaService(IRezervacijaRepository rezervacijaRepository, ISobaRepository sobaRepository, 
            IGenericRepository<Placanje> placanjeRepository, IKorisnikRepository korisnikRepository)
        {
            _rezervacijaRepository = rezervacijaRepository;
            _sobaRepository = sobaRepository;
            _placanjeRepository = placanjeRepository;
            _korisnikRepository = korisnikRepository;
        }

        public async Task<RezervacijaDto> CreateRezervacijaAsync(CreateRezervacijaDto dto, int korisnikId)
        {
            Soba soba = await _sobaRepository.GetByIdWithDetailsAsync(dto.SobaId);
            if (soba == null) throw new NotFoundException("Soba ne postoji.");

            var slobodneSobe = await _sobaRepository.GetSlobodneSobeAsync(dto.DatumOd, dto.DatumDo);

            if (!slobodneSobe.Any(s => s.Id == dto.SobaId)) 
                throw new BusinessRuleException("Soba nije slobodna za odabrani period.");

            int brojNoci = dto.DatumDo.DayNumber - dto.DatumOd.DayNumber;
            Rezervacija rezervacija = new Rezervacija
            {
                DatumOd = dto.DatumOd,
                DatumDo = dto.DatumDo,
                DatumKreiranja = DateTime.Now,
                Status = StatusRezervacije.NaCekanju,
                KorisnikId = korisnikId,
                SobaId = dto.SobaId
            };

            if (dto.UslugaIds != null && dto.UslugaIds.Count > 0)
            {
                rezervacija.RezervacijaUsluge = dto.UslugaIds.Select(id => new RezervacijaUsluga
                {
                    UslugaId = id,
                    Rezervacija = rezervacija
                }).ToList(); 
            }

            await _rezervacijaRepository.AddAsync(rezervacija);
            await _rezervacijaRepository.SaveChangesAsync();
            
            return new RezervacijaDto
            {
                Id = rezervacija.Id,
                DatumOd = rezervacija.DatumOd,
                DatumDo = rezervacija.DatumDo,
                DatumKreiranja = rezervacija.DatumKreiranja,
                Status = rezervacija.Status.ToString(),
                KorisnikId = rezervacija.KorisnikId,
                SobaId = rezervacija.SobaId,
                BrojSobe = soba.BrojSobe,
                HotelNaziv = soba.Hotel.Naziv,
                UkupanIznos = brojNoci * soba.TipSobe.CijenaPoNoci
            };
        }

        public async Task<RezervacijaDto> GetByIdAsync(int id)
        {
            Rezervacija rezervacija = await _rezervacijaRepository.GetByIdAsync(id);
            if (rezervacija == null) throw new NotFoundException("Rezervacija ne postoji.");

            Soba soba = await _sobaRepository.GetByIdWithDetailsAsync(rezervacija.SobaId);
            Korisnik korisnik = await _korisnikRepository.GetByIdAsync(rezervacija.KorisnikId);

            return new RezervacijaDto
            {
                Id = rezervacija.Id,
                DatumOd = rezervacija.DatumOd,
                DatumDo = rezervacija.DatumDo,
                DatumKreiranja = rezervacija.DatumKreiranja,
                Status = rezervacija.Status.ToString(),
                KorisnikId = rezervacija.KorisnikId,
                KorisnikIme = korisnik.Ime,
                KorisnikPrezime = korisnik.Prezime,
                SobaId = rezervacija.SobaId,
                BrojSobe = soba.BrojSobe,
                HotelNaziv = soba.Hotel.Naziv,
                UkupanIznos = (rezervacija.DatumDo.DayNumber - rezervacija.DatumOd.DayNumber) * soba.TipSobe.CijenaPoNoci
            };
        }

        public async Task<IEnumerable<RezervacijaDto>> GetByKorisnikAsync(int korisnikId)
        {
            var rezervacije = await _rezervacijaRepository.GetByKorisnikIdAsync(korisnikId);
            return rezervacije.Select(r => new RezervacijaDto
            {
                Id = r.Id,
                DatumOd = r.DatumOd,
                DatumDo = r.DatumDo,
                DatumKreiranja = r.DatumKreiranja,
                Status = r.Status.ToString(),
                KorisnikId = r.KorisnikId,
                KorisnikIme = r.Korisnik.Ime,
                KorisnikPrezime = r.Korisnik.Prezime,
                SobaId = r.SobaId,
                BrojSobe = r.Soba.BrojSobe,
                HotelNaziv = r.Soba.Hotel.Naziv,

            });
        }

        public async Task OtkaziRezervacijuAsync(int rezervacijaId, int korisnikId)
        {
            Rezervacija rezervacija = await _rezervacijaRepository.GetByIdAsync(rezervacijaId);
            if (rezervacija == null) throw new NotFoundException("Rezervacija ne postoji.");

            if (rezervacija.KorisnikId != korisnikId) throw new ForbiddenException("Nemate pravo otkazati ovu rezervaciju.");
            if (rezervacija.Status == StatusRezervacije.Zavrsena || rezervacija.Status == StatusRezervacije.Otkazana) 
                throw new BusinessRuleException("Ne možete otkazati završenu ili otkazanu rezervaciju.");

            rezervacija.Status = StatusRezervacije.Otkazana;
            _rezervacijaRepository.Update(rezervacija);
            await _rezervacijaRepository.SaveChangesAsync();
        }
    }
}
