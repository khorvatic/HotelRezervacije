using HotelRezervacije.Application.DTOs.Recenzija;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;

namespace HotelRezervacije.Application.Services
{
    public class RecenzijaService : IRecenzijaService
    {
        private readonly IRecenzijaRepository _recenzijaRepository;

        public RecenzijaService(IRecenzijaRepository recenzijaRepository)
        {
            _recenzijaRepository = recenzijaRepository;
        }

        public async Task<RecenzijaDto> CreateRecenzijaAsync(CreateRecenzijaDto createRecenzijaDto, int korisnikId)
        {
            var postojeca = await _recenzijaRepository.GetRecenzijaByKorisnikAndHotelAsync(korisnikId, createRecenzijaDto.HotelId);
            if (postojeca != null) throw new BusinessRuleException("Korisnik je već ostavio recenziju za ovaj hotel.");

            var recenzija = new Recenzija
            {
                KorisnikId = korisnikId,
                HotelId = createRecenzijaDto.HotelId,
                Ocjena = createRecenzijaDto.Ocjena,
                Komentar = createRecenzijaDto.Komentar
            };

            await _recenzijaRepository.AddAsync(recenzija);
            await _recenzijaRepository.SaveChangesAsync();

            return new RecenzijaDto
            {
                Id = recenzija.Id,
                Ocjena = recenzija.Ocjena,
                Komentar = recenzija.Komentar,
                DatumKreiranja = recenzija.DatumKreiranja,
                KorisnikId = recenzija.KorisnikId,
                HotelId = recenzija.HotelId
            };
        }

        public async Task DeleteRecenzijaAsync(int id, int korisnikId)
        {
            var zaBrisanje = await _recenzijaRepository.GetByIdWithDetailsAsync(id);
            if (zaBrisanje == null) throw new NotFoundException("Recenzija ne posoji");

            if (zaBrisanje.KorisnikId != korisnikId) throw new ForbiddenException("Korisnik nema pravo brisanja ove recenzije.");

            await _recenzijaRepository.DeleteAsync(id);
            await _recenzijaRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<RecenzijaDto>> GetAllRecenzijeZaHotelAsync(int hotelId)
        {
            var recenzije = await _recenzijaRepository.GetAllByHotelAsync(hotelId);

            return recenzije.Select(r => new RecenzijaDto
            {
                Id = r.Id,
                Ocjena = r.Ocjena,
                Komentar = r.Komentar,
                DatumKreiranja = r.DatumKreiranja,
                KorisnikId = r.KorisnikId,
                KorisnikIme = r.Korisnik.Ime,
                KorisnikPrezime = r.Korisnik.Prezime,
                HotelId = r.HotelId,
                HotelNaziv = r.Hotel.Naziv
            });
        }

        public async Task<IEnumerable<RecenzijaDto>> GetAllRecenzijeZaKorisnikaAsync(int korisnikId)
        {
            var recenzije = await _recenzijaRepository.GetAllByKorisnikAsync(korisnikId);

            return recenzije.Select(r => new RecenzijaDto
            {
                Id = r.Id,
                Ocjena = r.Ocjena,
                Komentar = r.Komentar,
                DatumKreiranja = r.DatumKreiranja,
                KorisnikId = r.KorisnikId,
                KorisnikIme = r.Korisnik.Ime,
                KorisnikPrezime = r.Korisnik.Prezime,
                HotelId = r.HotelId,
                HotelNaziv = r.Hotel.Naziv
            });
        }

        public async Task<RecenzijaDto> GetRecenzijaByIdAsync(int id)
        {
            var recenzija = await _recenzijaRepository.GetByIdWithDetailsAsync(id);
            if (recenzija == null) throw new NotFoundException("Recenzija ne postoji");

            return new RecenzijaDto
            {
                Id = recenzija.Id,
                Ocjena = recenzija.Ocjena,
                Komentar = recenzija.Komentar,
                DatumKreiranja = recenzija.DatumKreiranja,
                KorisnikId = recenzija.KorisnikId,
                KorisnikIme = recenzija.Korisnik.Ime,
                KorisnikPrezime = recenzija.Korisnik.Prezime,
                HotelId = recenzija.HotelId,
                HotelNaziv = recenzija.Hotel.Naziv
            };
        }

        public async Task<RecenzijaDto> UpdateRecenzijaAsync(int id, UpdateRecenzijaDto recenzijaDto, int korisnikId)
        {
            var r = await _recenzijaRepository.GetByIdWithDetailsAsync(id);
            if (r == null) throw new NotFoundException("Recenzija ne postoji");

            if (r.KorisnikId != korisnikId) throw new ForbiddenException("Korisnik nema pravo mijenjati tu recenziju");

            r.Ocjena = recenzijaDto.Ocjena;
            r.Komentar = recenzijaDto.Komentar;

            _recenzijaRepository.Update(r);
            await _recenzijaRepository.SaveChangesAsync();

            return new RecenzijaDto
            {
                Id = id,
                Ocjena = r.Ocjena,
                Komentar = r.Komentar,
                DatumKreiranja = r.DatumKreiranja,
                KorisnikId = korisnikId,
                KorisnikIme = r.Korisnik.Ime,
                KorisnikPrezime = r.Korisnik.Prezime,
                HotelId = r.HotelId,
                HotelNaziv = r.Hotel.Naziv
            };
        }
    }
}
