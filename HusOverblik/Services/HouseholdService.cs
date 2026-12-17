using HusOverblik.Data;
using HusOverblik.Help.Households;
using HusOverblik.Model;
using HusOverblik.Services.Interfaces;
using HusOverblik.Shared.DTO.Household;
using Microsoft.EntityFrameworkCore;

namespace HusOverblik.Services
{
    public class HouseholdService : IHouseholdService
    {
        private readonly ApplicationDbContext _context;

        public HouseholdService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<HouseholdDto>> GetAllAsync()
        {
            var households = await _context.Households.AsNoTracking().ToListAsync();

            return households.Select(HouseholdToDto.ToDto).ToList();
        }

        public async Task<HouseholdDto?> GetByUuidAsync(Guid uuid)
        {
            var households = await _context.Households
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Uuid == uuid);

            return households == null
                ? null
                : HouseholdToDto.ToDto(households);
        }

        public async Task<HouseholdDto?> GetDetailedByUuidAsync(Guid uuid)
        {
            var households = await _context.Households.AsNoTracking()
                .Include(h => h.Members)
                    .ThenInclude(a => a.ApplicationUser)
                .Include(h => h.Zoners)
                .FirstOrDefaultAsync(d => d.Uuid == uuid);

            return households == null
                ? null
                : HouseholdToDto.ToDetailedDto(households);
        }

        public async Task<Household?> GetModelByUuidAsync(Guid uuid)
        {
            var households = await _context.Households.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Uuid == uuid);

            return households == null
                ? null
                : households;
        }

        public async Task<HouseholdDto> CreateAsync(HouseholdDto dto)
        {
            var household = new Household
            {
                Uuid = Guid.NewGuid(),
                Name = dto.Name,
                Address = dto.Address
            };
            _context.Households.Add(household);
            await _context.SaveChangesAsync();
            return HouseholdToDto.ToDto(household);
        }

        public async Task<bool> UpdateAsync(Guid uuid, HouseholdDto dto)
        {
            var household = await _context.Households.FirstOrDefaultAsync(d => d.Uuid == uuid);

            if(household == null)
            {
                return false;
            }

            household.Name = dto.Name;
            household.Address = dto.Address;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid uuid)
        {
            var household = await _context.Households.FirstOrDefaultAsync(d => d.Uuid == uuid);

            if(household == null)
            {
                return false;
            }

            _context.Households.Remove(household);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
