using HusOverblik.Data;
using HusOverblik.Help.HouseholdMembers;
using HusOverblik.Help.Households;
using HusOverblik.Model;
using HusOverblik.Services.Interfaces;
using HusOverblik.Shared.DTO.Household;
using HusOverblik.Shared.DTO.HouseholdMember;
using Microsoft.EntityFrameworkCore;

namespace HusOverblik.Services
{
    public class HouseholdMemberService : IHouseholdMemberService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHouseholdService _householdService;

        public HouseholdMemberService(ApplicationDbContext context, IHouseholdService householdService)
        {
            _context = context;
            _householdService = householdService;
        }

        public async Task<List<HouseholdMemberDto>> GetAllAsync()
        {
            var householdMember = await _context.HouseholdMembers.AsNoTracking().ToListAsync();

            return householdMember.Select(HouseholdMemberToDto.ToDto).ToList();
        }

        public async Task<HouseholdMemberDto?> GetByUuidAsync(Guid uuid)
        {
           var householdMember = await _context.HouseholdMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Uuid == uuid);
            return householdMember == null
                ? null
                : HouseholdMemberToDto.ToDto(householdMember);
        }

        public async Task<HouseholdMemberDto?> GetDetailedByUuidAsync(Guid uuid)
        {
            var householdMember = await _context.HouseholdMembers
          .AsNoTracking()
          .Include(h => h.Household)
          .FirstOrDefaultAsync(d => d.Uuid == uuid);

            return householdMember == null
                ? null
                : HouseholdMemberToDto.ToDetailedDto(householdMember);
        }

        public async Task<HouseholdMember?> GetModelByUuidAsync(Guid uuid)
        {
            var householdMember = await _context.HouseholdMembers.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Uuid == uuid);

            return householdMember == null
                ? null
                : householdMember;
        }

        public async Task<HouseholdMemberDto> CreateAsync(HouseholdMemberDto dto)
        {

            Household household = await _householdService.GetModelByUuidAsync(dto.Household.Uuid);
            if (household == null)
            {
                return null;
            }

            var householdMember = new HouseholdMember
           {
               Uuid = Guid.NewGuid(),
               Household = household,

               ApplicationUserId = dto.ApplicationUserId,
               Role = dto.Role
           };
            _context.HouseholdMembers.Add(householdMember);
            await _context.SaveChangesAsync();
            return HouseholdMemberToDto.ToDto(householdMember);
        }

        public async Task<bool> UpdateAsync(Guid uuid, HouseholdMemberDto dto)
        {
            HouseholdMember householdMember = await _context.HouseholdMembers.FirstOrDefaultAsync(d => d.Uuid == uuid);

            if (householdMember == null)
            {
                return false;
            }

            householdMember.Role = dto.Role;

            await _context.SaveChangesAsync();

            return true;

        }

        public async Task<bool> DeleteAsync(Guid uuid)
        {
            var householdMember = await _context.HouseholdMembers.FirstOrDefaultAsync(d => d.Uuid == uuid);

            if (householdMember == null)
            {
                return false;
            }

            _context.HouseholdMembers.Remove(householdMember);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
