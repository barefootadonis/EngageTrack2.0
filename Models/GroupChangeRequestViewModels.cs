namespace EngageTrack.Models;

public sealed record GroupDashboardRow(Group Group, bool HasPendingChangeRequest)
{
    public static IQueryable<GroupDashboardRow> CreateQuery(
        IQueryable<Group> groups, IQueryable<GroupChangeRequest> requests, bool onlyPending = false)
    {
        var pendingRequests = requests.Where(request => request.Status == GroupChangeRequest.PendingStatus);
        if (onlyPending)
        {
            groups = groups.Where(group => pendingRequests.Any(request => request.GroupId == group.GroupId));
        }

        return groups.Select(group => new GroupDashboardRow(
            group, pendingRequests.Any(request => request.GroupId == group.GroupId)));
    }
}

public sealed record GroupChangeRequestRow(
    int RequestId,
    string StudentName,
    string StudentEmail,
    string GroupName,
    string Reason,
    string Status,
    DateTime DateSubmitted,
    string? Notes);

public sealed record StudentGroupChangePage(
    string StudentName,
    string? ActiveGroupName,
    IReadOnlyList<GroupChangeRequestRow> Requests)
{
    public bool HasPendingRequest =>
        Requests.Any(request => request.Status == GroupChangeRequest.PendingStatus);
}