using DockFlow.Application.Domain.Enums;

namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderUserResponse(string Name, string Initials, UserRole Role);
