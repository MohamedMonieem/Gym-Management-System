namespace Gym_Management_System.Entites
{
    public class Member : GymUser
    {
        public string Photo { get; set; } = null!;


        // Membership <=> Member
        //   1              M
        public ICollection<MemberShip> MemberSubScription { get; set; } = null!;
       // public ICollection<MemberShip> MemberSubScription { get; set; } = new HashSet<MemberShip>();

    }
}
