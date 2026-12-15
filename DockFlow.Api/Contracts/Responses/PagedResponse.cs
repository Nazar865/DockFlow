namespace DockFlow.Api.Contracts.Responses;

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize, int TotalPages);
