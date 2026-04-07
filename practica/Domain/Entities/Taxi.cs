using Domain.Entities.Vehicles;
using Domain.Enum.VehicleType;

namespace Domain.Entities.Taxi;

public class Taxi : Vehicle
{
    public Taxi()
    {
        Type = VehicleType.Taxi;
    }
    public double Totalkm { get; set; }
    public 
}