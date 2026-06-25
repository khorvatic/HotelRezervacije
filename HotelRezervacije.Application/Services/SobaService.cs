using HotelRezervacije.Application.DTOs.Soba;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class SobaService : ISobaService
    {
        private readonly ISobaRepository _sobaRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly ITipSobeRepository _tipSobeRepository;

        public SobaService(ISobaRepository sobaRepository, IHotelRepository hotelRepository, ITipSobeRepository tipSobeRepository)
        {
            _sobaRepository = sobaRepository;
            _hotelRepository = hotelRepository;
            _tipSobeRepository = tipSobeRepository;
        }

        public async Task<SobaDto> GetSobaByIdAsync(int id)
        {
            var soba = await _sobaRepository.GetByIdWithDetailsAsync(id);
            if (soba == null) throw new NotFoundException("Soba ne postoji");)

            return new SobaDto
            {
                Id = soba.Id,
                BrojSobe = soba.BrojSobe,
                Kat = soba.Kat,
                HotelId = soba.HotelId,
                HotelNaziv = soba.Hotel.Naziv,
                TipSobeId = soba.TipSobeId,
                TipSobeNaziv = soba.TipSobe.Naziv,
                CijenaPoNoci = soba.TipSobe.CijenaPoNoci
            };
        }

        public async Task<IEnumerable<SobaDto>> GetSlobodneSobeAsync(DateOnly datumOd, DateOnly datumDo)
        {
            var slobodneSobe = await _sobaRepository.GetSlobodneSobeAsync(datumOd, datumDo);

            return slobodneSobe.Select(soba => new SobaDto
            {
                Id = soba.Id,
                BrojSobe = soba.BrojSobe,
                Kat = soba.Kat,
                HotelId = soba.HotelId,
                HotelNaziv = soba.Hotel.Naziv,
                TipSobeId = soba.TipSobeId,
                TipSobeNaziv = soba.TipSobe.Naziv,
                CijenaPoNoci = soba.TipSobe.CijenaPoNoci
            }).ToList();

        }

        public async Task<IEnumerable<SobaDto>> GetSobeByHotelAsync(int hotelId)
        {
            var hotel = await _hotelRepository.GetByIdAsync(hotelId);
            if (hotel == null) throw new NotFoundException("Hotel ne postoji");

            var sobe = await _sobaRepository.GetSobeByHotelAsync(hotelId);

            return sobe.Select(soba => new SobaDto
            {
                Id = soba.Id,
                BrojSobe = soba.BrojSobe,
                Kat = soba.Kat,
                HotelId = soba.HotelId,
                HotelNaziv = soba.Hotel.Naziv,
                TipSobeId = soba.TipSobeId,
                TipSobeNaziv = soba.TipSobe.Naziv,
                CijenaPoNoci = soba.TipSobe.CijenaPoNoci
            }).ToList();
        }

        public async Task<SobaDto> CreateSobaAsync(CreateSobaDto sobaDto)
        {
            Soba postojeca = await _sobaRepository.GetByBrojSobeAndHotelIdAsync(sobaDto.BrojSobe, sobaDto.HotelId);
            if (postojeca != null) throw new BusinessRuleException("Takva soba vec postoji");

            var hotel = await _hotelRepository.GetByIdAsync(sobaDto.HotelId);
            if (hotel == null) throw new NotFoundException("Hotel ne postoji.");

            var tipSobe = await _tipSobeRepository.GetByIdAsync(sobaDto.TipSobeId);
            if (tipSobe == null) throw new NotFoundException("Tip sobe ne postoji.");

            var soba = new Soba
            {
                BrojSobe = sobaDto.BrojSobe,
                Kat = sobaDto.Kat,
                HotelId = sobaDto.HotelId,
                TipSobeId = sobaDto.TipSobeId
            };

            await _sobaRepository.AddAsync(soba);
            await _sobaRepository.SaveChangesAsync();

            var created = await _sobaRepository.GetByIdWithDetailsAsync(soba.Id);

            return new SobaDto
            {
                Id = created.Id,
                BrojSobe = created.BrojSobe,
                Kat = created.Kat,
                HotelId = created.HotelId,
                HotelNaziv = created.Hotel.Naziv,
                TipSobeId = created.TipSobeId,
                TipSobeNaziv = created.TipSobe.Naziv,
                CijenaPoNoci = created.TipSobe.CijenaPoNoci
            };
        }

        public async Task<SobaDto> UpdateSobaAsync(int id, CreateSobaDto sobaDto)
        {
            var postojeca = await _sobaRepository.GetByIdAsync(id);
            if (postojeca == null) throw new NotFoundException("Soba ne postoji");

            var hotel = await _hotelRepository.GetByIdAsync(sobaDto.HotelId);
            if (hotel == null) throw new NotFoundException("Hotel ne postoji.");

            var tipSobe = await _tipSobeRepository.GetByIdAsync(sobaDto.TipSobeId);
            if (tipSobe == null) throw new NotFoundException("Tip sobe ne postoji.");

            postojeca.BrojSobe = sobaDto.BrojSobe;
            postojeca.Kat = sobaDto.Kat;
            postojeca.HotelId = sobaDto.HotelId;
            postojeca.TipSobeId = sobaDto.TipSobeId;

            _sobaRepository.Update(postojeca);
            await _sobaRepository.SaveChangesAsync();

            var updated = await _sobaRepository.GetByIdWithDetailsAsync(postojeca.Id);

            return new SobaDto
            {
                Id = updated.Id,
                BrojSobe = updated.BrojSobe,
                Kat = updated.Kat,
                HotelId = updated.HotelId,
                HotelNaziv = updated.Hotel.Naziv,
                TipSobeId = updated.TipSobeId,
                TipSobeNaziv = updated.TipSobe.Naziv,
                CijenaPoNoci = updated.TipSobe.CijenaPoNoci
            };
        }

        public async Task DeleteSobaAsync(int id)
        {
            var postojeca = await _sobaRepository.GetByIdAsync(id);
            if (postojeca == null) throw new NotFoundException("Soba ne postoji");

            await _sobaRepository.DeleteAsync(id);
            await _sobaRepository.SaveChangesAsync();
        }

    }
}
