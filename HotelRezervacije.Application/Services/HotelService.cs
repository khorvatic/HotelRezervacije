using HotelRezervacije.Application.DTOs.Hotel;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _hotelRepository;
        private readonly ISobaRepository _sobaRepository;

        public HotelService(IHotelRepository hotelRepository, ISobaRepository sobaRepository)
        {
            _hotelRepository = hotelRepository;
            _sobaRepository = sobaRepository;
        }

        public async Task<IEnumerable<HotelDto>> GetAllAsync()
        {
            var hoteli = await _hotelRepository.GetAllAsync();
            return hoteli.Select(h => new HotelDto {
                Id = h.Id,
                Naziv = h.Naziv,
                Adresa = h.Adresa,
                Grad = h.Grad,
                Opis = h.Opis,
                BrojZvjezdica = h.BrojZvjezdica
            });
        }

        public async Task<HotelDto> CreateAsync(CreateHotelDto hotelDto)
        {
            var postojeci = await _hotelRepository.GetByNazivAsync(hotelDto.Naziv);
            if (postojeci != null && postojeci.Grad == hotelDto.Grad)
                throw new BusinessRuleException("Hotel sa ovim nazivom već postoji.");

            var hotel = new Hotel
            {
                Naziv = hotelDto.Naziv,
                Adresa = hotelDto.Adresa,
                Grad = hotelDto.Grad,
                Opis = hotelDto.Opis,
                BrojZvjezdica = hotelDto.BrojZvjezdica
            };

            await _hotelRepository.AddAsync(hotel);
            await _hotelRepository.SaveChangesAsync();

            return new HotelDto
            {
                Id = hotel.Id,
                Naziv = hotel.Naziv,
                Adresa = hotel.Adresa,
                Grad = hotel.Grad,
                Opis = hotel.Opis,
                BrojZvjezdica = hotel.BrojZvjezdica
            };
        }

        public async Task<HotelDto> GetByIdAsync(int id)
        {
            var hotel = await _hotelRepository.GetByIdAsync(id);
            if (hotel == null) throw new NotFoundException("Hotel nije pronađen.");

            return new HotelDto
            {
                Id = hotel.Id,
                Naziv = hotel.Naziv,
                Adresa = hotel.Adresa,
                Grad = hotel.Grad,
                Opis = hotel.Opis,
                BrojZvjezdica = hotel.BrojZvjezdica
            };
        }

        public async Task<HotelDto> Replace(CreateHotelDto hotelDto, int hotelId)
        {
            var postojeci = await _hotelRepository.GetByIdAsync(hotelId);
            if (postojeci == null) throw new NotFoundException("Hotel nije pronađen.");

            postojeci.Naziv = hotelDto.Naziv;
            postojeci.Adresa = hotelDto.Adresa;
            postojeci.Grad = hotelDto.Grad;
            postojeci.Opis = hotelDto.Opis;
            postojeci.BrojZvjezdica = hotelDto.BrojZvjezdica;

            _hotelRepository.Update(postojeci);
            await _hotelRepository.SaveChangesAsync();

            return new HotelDto
            {
                Id = postojeci.Id,
                Naziv = postojeci.Naziv,
                Adresa = postojeci.Adresa,
                Grad = postojeci.Grad,
                Opis = postojeci.Opis,
                BrojZvjezdica = postojeci.BrojZvjezdica
            };
        }

        public async Task DeleteAsync(int id)
        {
            var postojeci = await _hotelRepository.GetByIdAsync(id);
            if (postojeci == null) throw new NotFoundException("Hotel nije pronađen.");

            var sobe = await _sobaRepository.GetSobeByHotelAsync(id);
            if (sobe.Any()) throw new BusinessRuleException("Hotel ima postojece sobe i ne moze se obrisati dok se ne uklone");

            await _hotelRepository.DeleteAsync(id);
            await _hotelRepository.SaveChangesAsync();
        }
    }
}
