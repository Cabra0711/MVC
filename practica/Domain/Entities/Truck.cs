using Domain.Entities.Vehicles;
using Domain.Enum.VehicleType;

namespace Domain.Entities.Truck;

public class Truck : Vehicle
{
    public Truck()
    {
        Type = VehicleType.Truck;
        
    }
    public double MaxWeight { get; set; }
    public double TotalWeight { get; set; }
}


