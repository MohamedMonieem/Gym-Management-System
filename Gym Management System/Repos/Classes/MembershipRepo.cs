using Gym_Management_System.DB_Context;
using Gym_Management_System.Entites;
using Gym_Management_System.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repos.Classes
{
    public class MembershipRepo : IMemberShip
    {
       

        // ht3amel hna m3 dbcontect
        public MembershipRepo(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        private GymDbContext dbContext;  // alt + enter 


        public async Task<bool> AnySync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct)
        {
            return await  dbContext.MembersShips.AnyAsync(expression, ct);
        }

      
    }
}
