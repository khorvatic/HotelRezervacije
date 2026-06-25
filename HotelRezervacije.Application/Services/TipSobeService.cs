using HotelRezervacije.Application.DTOs.TipSobe;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Domain.Exceptions;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Application.Services
{
    public class TipSobeService : ITipSobeService
    {
        private readonly ITipSobeRepository _tipSobeRepository;

        public TipSobeService(ITipSobeRepository tipSobeRepository)
        {
            _tipSobeRepository = tipSobeRepository;
        }

        public async Task<TipSobeDto> CreateTipSobeAsync(CreateTipSobeDto tipSobeDto)
        {
            var postojeci = await _tipSobeRepository.GetByNazivAndKapacitetAsync(tipSobeDto.Naziv, tipSobeDto.Kapacitet);
            if (postojeci != null) throw new BusinessRuleException("Tip sobe sa istim nazivom i kapacitetom već postoji.");

            var tipSobe = new TipSobe
            {
                Naziv = tipSobeDto.Naziv,
                CijenaPoNoci = tipSobeDto.CijenaPoNoci,
                Kapacitet = tipSobeDto.Kapacitet
            };

            await _tipSobeRepository.AddAsync(tipSobe);
            await _tipSobeRepository.SaveChangesAsync();

            return new TipSobeDto
            {
                Id = tipSobe.Id,
                Naziv = tipSobe.Naziv,
                CijenaPoNoci = tipSobe.CijenaPoNoci,
                Kapacitet = tipSobe.Kapacitet
            };
        }

        public async Task DeleteTipSobeAsync(int id)
        {
            if (await _tipSobeRepository.GetByIdAsync(id) == null) throw new NotFoundException("Tip sobe ne postoji");

            await _tipSobeRepository.DeleteAsync(id);
            await _tipSobeRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<TipSobeDto>> GetAllTipSobeAsync()
        {
            var tipSobe = await _tipSobeRepository.GetAllAsync();
            return tipSobe.Select(t => new TipSobeDto
            {
                Id = t.Id,
                Naziv = t.Naziv,
                CijenaPoNoci = t.CijenaPoNoci,
                Kapacitet = t.Kapacitet
            });
        }

        public async Task<TipSobeDto> GetTipSobeByIdAsync(int id)
        {
            var tipSobe = await _tipSobeRepository.GetByIdAsync(id);
            if (tipSobe == null) throw new NotFoundException("Tip sobe ne postoji");

            return new TipSobeDto
            {
                Id = tipSobe.Id,
                Naziv = tipSobe.Naziv,
                CijenaPoNoci = tipSobe.CijenaPoNoci,
                Kapacitet = tipSobe.Kapacitet
            };
        }

        public async Task<TipSobeDto> UpdateTipSobeAsync(int id, CreateTipSobeDto tipSobeDto)
        {
            var tipSobe = await _tipSobeRepository.GetByIdAsync(id);
            if (tipSobe == null) throw new NotFoundException("Tip sobe ne postoji");

            tipSobe.Naziv = tipSobeDto.Naziv;
            tipSobe.CijenaPoNoci = tipSobeDto.CijenaPoNoci;
            tipSobe.Kapacitet = tipSobeDto.Kapacitet;

            _tipSobeRepository.Update(tipSobe);
            await _tipSobeRepository.SaveChangesAsync();

            return new TipSobeDto
            {
                Id = tipSobe.Id,
                Naziv = tipSobe.Naziv,
                CijenaPoNoci = tipSobe.CijenaPoNoci,
                Kapacitet = tipSobe.Kapacitet
            };
        }
    }
}
