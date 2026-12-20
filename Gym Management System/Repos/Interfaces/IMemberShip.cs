using Gym_Management_System.Entites;
using System.Linq.Expressions;

namespace Gym_Management_System.Repos.Interfaces
{
    public interface IMemberShip
    {
        Task<bool> AnySync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct);
    }
}
