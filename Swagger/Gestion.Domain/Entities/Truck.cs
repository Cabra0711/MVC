using Gestion.Domain.Entities;
using Gestion.Domain.Enums;

namespace Gestion.Domain;

public class Truck : Vehicle
{
    public override VehicleType Type => VehicleType.Truck;
}
