using HotelRezervacije.Application.DTOs.Placanje;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class PlacanjeService : IPlacanjeService
    {
        private readonly IPlacanjeRepository _placanjeRepository;
        private readonly IRezervacijaRepository _rezervacijaRepository;
        private readonly ISobaRepository _sobaRepository;

        public PlacanjeService(IPlacanjeRepository placanjeRepository, IRezervacijaRepository rezervacijaRepository, ISobaRepository sobaRepository)
        {
            _placanjeRepository = placanjeRepository;
            _rezervacijaRepository = rezervacijaRepository;
            _sobaRepository = sobaRepository;
        }

        public async Task<PlacanjeDto> CreatePlacanjeAsync(CreatePlacanjeDto dto, int korisnikId)
        {
            var rezervacija = await _rezervacijaRepository.GetByIdAsync(dto.RezervacijaId);
            if (rezervacija == null) throw new NotFoundException("Rezervacija ne postoji.");

            if (rezervacija.KorisnikId != korisnikId)
                throw new ForbiddenException("Nemate pravo platiti ovu rezervaciju.");

            if (rezervacija.Status == StatusRezervacije.Otkazana)
                throw new BusinessRuleException("Ne mozete platiti otkazanu rezervaciju.");

            var postojece = await _placanjeRepository.GetByRezervacijaIdAsync(dto.RezervacijaId);
            if (postojece != null) throw new BusinessRuleException("Rezervacija je vec placena.");

            if (!Enum.TryParse<Metoda>(dto.MetodaPlacanja, out var metoda))
                throw new BusinessRuleException("Nepoznata metoda placanja");

            var soba = await _sobaRepository.GetByIdWithDetailsAsync(rezervacija.SobaId);
            int brojNoci = rezervacija.DatumDo.DayNumber - rezervacija.DatumOd.DayNumber;

            var placanje = new Placanje
            {
                Iznos = brojNoci * soba.TipSobe.CijenaPoNoci,
                MetodaPlacanja = metoda,
                StatusPlacanja = Status.Placeno,
                DatumPlacanja = DateTime.Now,
                RezervacijaId = dto.RezervacijaId,
            };

            await _placanjeRepository.AddAsync(placanje);

            rezervacija.Status = StatusRezervacije.Potvrdena;
            _rezervacijaRepository.Update(rezervacija);

            await _placanjeRepository.SaveChangesAsync();

            return new PlacanjeDto
            {
                Id = placanje.Id,
                Iznos = placanje.Iznos,
                MetodaPlacanja = placanje.MetodaPlacanja.ToString(),
                StatusPlacanja = placanje.StatusPlacanja.ToString(),
                DatumPlacanja = placanje.DatumPlacanja,
                RezervacijaId = placanje.RezervacijaId
            };
        }

        public async Task<PlacanjeDto> GetByRezervacijaIdAsync(int rezervacijaId, int korisnikId)
        {
            var placanje = await _placanjeRepository.GetByRezervacijaIdAsync(rezervacijaId);
            if (placanje == null) throw new NotFoundException("Placanje ne postoji.");

            if (placanje.Rezervacija.KorisnikId != korisnikId)
                throw new ForbiddenException("Nemate pravo pregledavati tuda placanja.");

            return new PlacanjeDto
            {
                Id = placanje.Id,
                Iznos = placanje.Iznos,
                MetodaPlacanja = placanje.MetodaPlacanja.ToString(),
                StatusPlacanja = placanje.StatusPlacanja.ToString(),
                DatumPlacanja = placanje.DatumPlacanja,
                RezervacijaId = placanje.RezervacijaId
            };
        }
    }
}
