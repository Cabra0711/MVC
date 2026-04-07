using Domain.Enum.UserStatus; 

namespace Domain.Entities.Driver; 

public class Driver
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Licence { get; set; }
    public UserStatus Status { get; set; }
}