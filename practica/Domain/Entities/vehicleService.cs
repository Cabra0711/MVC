using Domain.Enum.VehicleType;

namespace Domain.Entities.VehicleService;

public class VehicleService
{
    public int Id { get; set; }
    public string Origin { get; set; }
    public string Destination { get; set; }
    public int Distance { get; set; }
    public VehicleType Status { get; set; }
    public decimal InitialPrice { get; set; }
    
}

