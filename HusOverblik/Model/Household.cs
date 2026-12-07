namespace HusOverblik.Model
{
    public class Household: BaseEntity
    {
        public ICollection<HouseholdMember> Members { get; set; } = new List<HouseholdMember>();
    }
}
