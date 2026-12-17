using HusOverblik.Data;
using HusOverblik.Help.Zoners;
using HusOverblik.Model;
using HusOverblik.Services.Interfaces;
using HusOverblik.Shared.DTO.Zoner;
using Microsoft.EntityFrameworkCore;

namespace HusOverblik.Services
{
    public class ZonerService : IZonerService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHouseholdService _householdService;
        private readonly ITemperatureTypesService _temperatureTypesService;

        public ZonerService(
            ApplicationDbContext context,
            IHouseholdService householdService,
            ITemperatureTypesService temperatureTypesService)
        {
            _context = context;
            _householdService = householdService;
            _temperatureTypesService = temperatureTypesService;
        }

        public async Task<List<ZonerDto>> GetAllAsync()
        {
            var zoners = await _context.Zoners.AsNoTracking().ToListAsync();
            return zoners.Select(ZonerToDto.ToDto).ToList();
        }

        public async Task<ZonerDto?> GetByUuidAsync(Guid uuid)
        {
            var zoner = await _context.Zoners
                .AsNoTracking()
                .FirstOrDefaultAsync(z => z.Uuid == uuid);

            return zoner == null ? null : ZonerToDto.ToDto(zoner);
        }

        public async Task<ZonerDto?> GetDetailedByUuidAsync(Guid uuid)
        {
            var zoner = await _context.Zoners
                .AsNoTracking()
                .Include(z => z.TemperatureType)
                .Include(z => z.Household)
                .FirstOrDefaultAsync(z => z.Uuid == uuid);

            return zoner == null ? null : ZonerToDto.ToDetailedDto(zoner);
        }

        public async Task<Zoner?> GetModelByUuidAsync(Guid uuid)
        {
            var zoner = await _context.Zoners
                .AsNoTracking()
                .FirstOrDefaultAsync(z => z.Uuid == uuid);

            return zoner;
        }

        public async Task<ZonerDto> CreateAsync(ZonerDto dto)
        {
            if (dto.Household == null || dto.TemperatureType == null)
            {
                return null!;
            }

            var household = await _householdService.GetModelByUuidAsync(dto.Household.Uuid);
            var temperatureType = await _temperatureTypesService.GetModelByUuidAsync(dto.TemperatureType.Uuid);

            if (household == null || temperatureType == null)
            {
                return null!;
            }

            var zoner = new Zoner
            {
                Uuid = Guid.NewGuid(),
                Name = dto.Name,
                Household = household,
                TemperatureType = temperatureType
            };

            _context.Zoners.Add(zoner);
            await _context.SaveChangesAsync();

            return ZonerToDto.ToDto(zoner);
        }

        public async Task<bool> UpdateAsync(Guid uuid, ZonerDto dto)
        {
            var zoner = await _context.Zoners.FirstOrDefaultAsync(z => z.Uuid == uuid);

            if (zoner == null)
            {
                return false;
            }

            zoner.Name = dto.Name;

            if (dto.Household != null)
            {
                var household = await _householdService.GetModelByUuidAsync(dto.Household.Uuid);
                if (household == null)
                {
                    return false;
                }

                zoner.Household = household;
            }

            if (dto.TemperatureType != null)
            {
                var temperatureType = await _temperatureTypesService.GetModelByUuidAsync(dto.TemperatureType.Uuid);
                if (temperatureType == null)
                {
                    return false;
                }

                zoner.TemperatureType = temperatureType;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid uuid)
        {
            var zoner = await _context.Zoners.FirstOrDefaultAsync(z => z.Uuid == uuid);

            if (zoner == null)
            {
                return false;
            }

            _context.Zoners.Remove(zoner);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
