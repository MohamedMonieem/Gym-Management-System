namespace Gym_Management_System.Entites
{
    public class Session : BaseEntity
    {
        public string? Description  { get; set; }
        public int Capacity { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }


        // session <=> Traniner
        //  M            1
        public int TrainerId { get; set; }   //fk
        public Trainer Trainer { get; set; } = null!;


    }
}
