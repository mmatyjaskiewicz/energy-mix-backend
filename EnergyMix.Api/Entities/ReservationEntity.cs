namespace EnergyMix.Api.Entities;

public class ReservationEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ChargerId { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
}
