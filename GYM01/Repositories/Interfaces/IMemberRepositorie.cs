using GYM01.Entities;
namespace GYM01.Repositories.Interfaces
{
    public interface IMemberRepositorie
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

    }
}
