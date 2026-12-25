using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Data;

public interface ITeamService
{
    Task<IReadOnlyList<TeamMember>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<TeamMember, Failure>> AddAsync(TeamMember member, CancellationToken cancellationToken = default);

    Task<Result<TeamMember, Failure>> UpdateAsync(TeamMember member, CancellationToken cancellationToken = default);

    Task<Result<TeamMember, Failure>> RemoveAsync(int id, CancellationToken cancellationToken = default);
}