using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Data.Sample;

internal sealed class InMemoryTeamService : ITeamService
{
    private readonly Lock _lock = new();
    private readonly List<TeamMember> _members = SampleData.Team();
    private int _lastId;

    public InMemoryTeamService()
    {
        _lastId = _members.Count;
    }

    public Task<IReadOnlyList<TeamMember>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<TeamMember>>([.. _members]);
        }
    }

    public Task<Result<TeamMember, Failure>> AddAsync(TeamMember member, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (_members.Exists(other => string.Equals(other.Email, member.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult<Result<TeamMember, Failure>>(new ConflictError($"{member.Email} is already on the team."));
            }

            TeamMember added = member with { Id = ++_lastId };
            _members.Add(added);
            return Task.FromResult<Result<TeamMember, Failure>>(added);
        }
    }

    public Task<Result<TeamMember, Failure>> UpdateAsync(TeamMember member, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            int index = _members.FindIndex(candidate => candidate.Id == member.Id);
            if (index < 0)
            {
                return Task.FromResult(NotFound());
            }

            _members[index] = member;
            return Task.FromResult<Result<TeamMember, Failure>>(member);
        }
    }

    public Task<Result<TeamMember, Failure>> RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            TeamMember? member = _members.Find(candidate => candidate.Id == id);
            if (member is null)
            {
                return Task.FromResult(NotFound());
            }

            _members.Remove(member);
            return Task.FromResult<Result<TeamMember, Failure>>(member);
        }
    }

    private static Result<TeamMember, Failure> NotFound()
    {
        return new NotFoundError("This person is no longer on the team.");
    }
}