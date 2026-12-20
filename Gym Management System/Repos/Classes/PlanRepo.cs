using Gym_Management_System.DB_Context;
using Gym_Management_System.Entites;
using Gym_Management_System.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Repos.Classes
{
    public class PlanRepo : IPlan
    {


        // Implement Interface & methods

        // محتاج اجيب الداتا بيز بقى عشان اجيب البلان 
        //private GymDbContext dbContext = new();
       
        public PlanRepo(GymDbContext context)        // ctor => inject db in repo and make crete field for dbcontext 
        {
            dbContext = context;
        }
        private GymDbContext dbContext;



        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetAllPlansById( int id , CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync( [id], ct);
          //  return await dbContext.Plans.FindAsync(new object[] { id }, ct);
        }


        //public async Task<Plan>Edit(int id)
        //{
        //    return await 
        //}
    }
}
