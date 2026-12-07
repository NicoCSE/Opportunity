namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.ValueObjects;

public record Period(DateOnly StartDate, DateOnly EndDate)
{
    public bool IsWithinPeriod(DateOnly date) => date >= StartDate && date <= EndDate;
    
}