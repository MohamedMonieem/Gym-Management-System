namespace Gym_Management_System.Entites
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Decimal Price { get; set; }

        public string? Description { get; set; }
        public int DurationDate { get; set; }
        public bool IsActive { get; set; }

        // Membership <=> Plan
        //   1              M
        public ICollection<MemberShip> PlanSubScription { get; set; } = null!;


    }
}
