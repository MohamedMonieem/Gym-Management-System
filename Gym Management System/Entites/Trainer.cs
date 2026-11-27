using Gym_Management_System.Entites.Enum;

namespace Gym_Management_System.Entites
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Speciallist Speciallist { get; set; }


        // session <=> Traniner
        //  M            1
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
