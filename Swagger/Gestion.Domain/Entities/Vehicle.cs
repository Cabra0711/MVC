using Gestion.Domain.Enums;

namespace Gestion.Domain.Entities;

public abstract class Vehicle
{
    public int Id { get; set; }
    public string Plate { get; set; }
    public abstract VehicleType Type { get; }
    public int Capacity { get; set; }
    public VehicleStatus Status { get; set; }
}
