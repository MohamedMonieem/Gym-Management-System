using Gym_Management_System.Entites;

namespace Gym_Management_System.Repos.Interfaces
{
    public interface IPlan
    {
        // proto Type of methods // signiture of methods // Declaration of methods

        // Get All Plans
        Task<IEnumerable <Plan>> GetAllPlansAsync  (CancellationToken ct = default);


        // Get PlanById
        Task<Plan?> GetAllPlansById(int id ,CancellationToken ct = default);

      

    }
}
