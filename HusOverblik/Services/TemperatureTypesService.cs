using HusOverblik.Data;
using HusOverblik.Help.Households;
using HusOverblik.Help.TemperatureTypes;
using HusOverblik.Model;
using HusOverblik.Services.Interfaces;
using HusOverblik.Shared.DTO.TemperatureType;
using Microsoft.EntityFrameworkCore;

namespace HusOverblik.Services
{
    public class TemperatureTypesService : ITemperatureTypesService
    {

        private readonly ApplicationDbContext _context;

        public TemperatureTypesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TemperatureTypeDto>> GetAllAsync()
        {
            var temperatureTypes = await _context.TemperatureTypes.AsNoTracking().ToListAsync();

            return temperatureTypes.Select(TemperatureTypeToDto.ToDto).ToList();
        }

        public async Task<TemperatureTypeDto?> GetByUuidAsync(Guid uuid)
        {
            var temperatureType = await _context.TemperatureTypes.AsNoTracking().FirstOrDefaultAsync(t => t.Uuid == uuid);
            return temperatureType != null ? TemperatureTypeToDto.ToDto(temperatureType) : null;
        }

        public async Task<TemperatureTypeDto?> GetDetailedByUuidAsync(Guid uuid)
        {
            var temperatureType = await _context.TemperatureTypes.AsNoTracking()
                .Include(z => z.Zoners)
                .FirstOrDefaultAsync(t => t.Uuid == uuid);

            return temperatureType != null ? TemperatureTypeToDto.ToDetailedDto(temperatureType) : null;
        }

        public async Task<TemperatureType?> GetModelByUuidAsync(Guid uuid)
        {
            var temperatureType = await _context.TemperatureTypes.AsNoTracking()
                 .FirstOrDefaultAsync(d => d.Uuid == uuid);

            return temperatureType == null
                ? null
                : temperatureType;
        }

        public async Task<TemperatureTypeDto> CreateAsync(TemperatureTypeDto dto)
        {
            var temperatureType = new TemperatureType
            {
                Name = dto.Name,
            };

            _context.TemperatureTypes.Add(temperatureType);
            await _context.SaveChangesAsync();
            return TemperatureTypeToDto.ToDto(temperatureType);
        }

        public async Task<bool> UpdateAsync(Guid uuid, TemperatureTypeDto dto)
        {
            var temperatureType = await _context.TemperatureTypes.FirstOrDefaultAsync(d => d.Uuid == uuid);

            if (temperatureType == null)
            {
                return false;
            }

            temperatureType.Name = dto.Name;
           
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid uuid)
        {
            var temperatureType = await _context.TemperatureTypes.FirstOrDefaultAsync(d => d.Uuid == uuid);

            if (temperatureType == null)
            {
                return false;
            }

            _context.TemperatureTypes.Remove(temperatureType);
            await _context.SaveChangesAsync();

            return true;

        }
    }
}
