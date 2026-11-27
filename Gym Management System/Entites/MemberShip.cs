namespace Gym_Management_System.Entites
{
    public class MemberShip : BaseEntity
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        // Membership <=> Member
        //   1              M

        public int MemberId { get; set; }    //fk
        public Member Member { get; set; } = null!;  //Navigation


        // Membership <=> Plan
        //   1              M
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;



    }
}
