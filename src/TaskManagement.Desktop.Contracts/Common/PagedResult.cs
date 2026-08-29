namespace TaskManagement.Desktop.Contracts.Common;

public sealed record PagedResult<T>(List<T> Items, int Page, int Limit, int TotalCount);
