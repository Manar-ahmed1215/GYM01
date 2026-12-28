using GYM01.Contexts;
using GYM01.Entities;
using GYM01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GYM01.Repositories.Classes
{
    public class MemberRepositories : IMemberRepositorie
    {
        private readonly GymDbContext _dbcontext;

        public MemberRepositories(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct=default)
        {
           return await _dbcontext.Members.AsTracking().ToListAsync(cancellationToken: ct);
        }
    }
}
