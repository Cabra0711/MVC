using Domain.Enum.VehicleType;

namespace Domain.Entities.Vehicles;

public abstract class Vehicle
{
    public int Id { get; set; }
    public string Plate {get; set;}
    public VehicleType Type {get; protected set;}
    public int Capacity {get; set;}
    public VehicleStatus Status {get; set;}
}
