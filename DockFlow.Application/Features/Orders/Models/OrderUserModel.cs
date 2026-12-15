using DockFlow.Application.Domain.Enums;

namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderUserModel(string Name, string Initials, UserRole Role);
