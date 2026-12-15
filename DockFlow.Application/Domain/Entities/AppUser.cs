using DockFlow.Application.Domain.Enums;

namespace DockFlow.Application.Domain.Entities;

public sealed class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Initials { get; set; } = null!;
    public UserRole Role { get; set; }
}
