using HotelRezervacije.Application.DTOs.Usluga;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class UslugaService : IUslugaService
    {
        private readonly IUslugaRepository _uslugaRepository;

        public UslugaService(IUslugaRepository uslugaRepository)
        {
            _uslugaRepository = uslugaRepository;
        }

        public async Task<UslugaDto> CreateUslugaAsync(CreateUslugaDto uslugaDto)
        {
            var postojeca = await _uslugaRepository.GetByNazivAndCijenaAsync(uslugaDto.Naziv, uslugaDto.Cijena);
            if (postojeca != null) throw new BusinessRuleException("Usluga sa istim nazivom i cijenom već postoji.");

            var nova = new Usluga
            {
                Naziv = uslugaDto.Naziv,
                Cijena = uslugaDto.Cijena
            };
            await _uslugaRepository.AddAsync(nova);
            await _uslugaRepository.SaveChangesAsync();

            return new UslugaDto
            {
                Id = nova.Id,
                Naziv = nova.Naziv,
                Cijena = nova.Cijena
            };
        }

        public async Task DeleteUslugaAsync(int id)
        {
            var usluga = await _uslugaRepository.GetByIdAsync(id);
            if (usluga == null) throw new NotFoundException("Usluga ne postoji");

            await _uslugaRepository.DeleteAsync(id);
            await _uslugaRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<UslugaDto>> GetAllUslugeAsync()
        {
            var usluge = await _uslugaRepository.GetAllAsync();

            return usluge.Select(u => new UslugaDto
            {
                Id = u.Id,
                Naziv = u.Naziv,
                Cijena = u.Cijena
            });
        }

        public async Task<UslugaDto> GetUslugaByIdAsync(int id)
        {
            var usluga = await _uslugaRepository.GetByIdAsync(id);
            if (usluga == null) throw new NotFoundException("Usluga ne postoji");

            return new UslugaDto
            {
                Id = usluga.Id,
                Naziv = usluga.Naziv,
                Cijena = usluga.Cijena
            };
        }

        public async Task<UslugaDto> UpdateUslugaAsync(int id, CreateUslugaDto uslugaDto)
        {
            var postojeca = await _uslugaRepository.GetByIdAsync(id);
            if (postojeca == null) throw new NotFoundException("Usluga ne postoji");

            postojeca.Naziv = uslugaDto.Naziv;
            postojeca.Cijena = uslugaDto.Cijena;

            _uslugaRepository.Update(postojeca);
            await _uslugaRepository.SaveChangesAsync();

            return new UslugaDto
            {
                Id = postojeca.Id,
                Naziv = postojeca.Naziv,
                Cijena = postojeca.Cijena
            };
        }
    }
}
