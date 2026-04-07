using Gestion.Domain.Enums;

namespace Gestion.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Licence { get; set; } = string.Empty;
    public UserStatus Status { get; set; }
}