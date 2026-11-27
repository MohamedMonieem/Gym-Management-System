using Gym_Management_System.Entites.Enum;

namespace Gym_Management_System.Entites
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public Address Address { get; set; } = null!;

        public Gender Gender { get; set; }
        public DateOnly DOB { get; set; }


    }
}
