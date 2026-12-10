using EnergyMix.Api.DTOs.Requests;
using EnergyMix.Api.DTOs.Responses;
using EnergyMix.Api.Entities;
using EnergyMix.Api.Exceptions;
using EnergyMix.Api.Interfaces;
using EnergyMix.Api.Services;
using Moq;

namespace EnergyMix.Tests.Services;

public class ReservationServiceTests
{
    [Theory, InlineData(0), InlineData(7)]
    public async Task CreateReservationAsync_ShouldRejectHoursOutsideRange(int hours)
    {
        var repository = new Mock<IReservationRepository>(MockBehavior.Strict);
        var service = new ReservationService(repository.Object);
        var request = new CreateReservationRequest(Guid.NewGuid(), DateTime.UtcNow.AddDays(1), hours);

        await Assert.ThrowsAsync<InvalidHoursException>(() => service.CreateReservationAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task CreateReservationAsync_ShouldRejectPastStart()
    {
        var repository = new Mock<IReservationRepository>(MockBehavior.Strict);
        var service = new ReservationService(repository.Object);
        var request = new CreateReservationRequest(Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), 2);

        var exception = await Assert.ThrowsAsync<InvalidReservationException>(() => service.CreateReservationAsync(Guid.NewGuid(), request));

        Assert.Equal("Start time must be in the future.", exception.Message);
    }

    [Fact]
    public async Task CreateReservationAsync_ShouldRejectStartWithoutTimeZone()
    {
        var repository = new Mock<IReservationRepository>(MockBehavior.Strict);
        var service = new ReservationService(repository.Object);
        var startsAt = DateTime.SpecifyKind(DateTime.UtcNow.AddDays(1), DateTimeKind.Unspecified);
        var request = new CreateReservationRequest(Guid.NewGuid(), startsAt, 2);

        var exception = await Assert.ThrowsAsync<InvalidReservationException>(() => service.CreateReservationAsync(Guid.NewGuid(), request));

        Assert.Equal("Start time must include a UTC offset.", exception.Message);
    }

    [Theory, InlineData(1), InlineData(6)]
    public async Task CreateReservationAsync_ShouldStoreUtcTimesAndOwner(int hours)
    {
        var userId = Guid.NewGuid();
        var chargerId = Guid.NewGuid();
        var startsAtUtc = DateTime.UtcNow.Date.AddDays(2).AddHours(10);
        var endsAtUtc = startsAtUtc.AddHours(hours);
        var request = new CreateReservationRequest(chargerId, startsAtUtc.ToLocalTime(), hours);
        var repository = new Mock<IReservationRepository>();
        ReservationEntity? savedReservation = null;
        repository.Setup(repo => repo.CreateReservationAsync(It.IsAny<ReservationEntity>()))
            .Callback<ReservationEntity>(entry => savedReservation = entry).ReturnsAsync(ReservationCreationResult.Created);
        var service = new ReservationService(repository.Object);

        var (result, reservation) = await service.CreateReservationAsync(userId, request);

        Assert.Equal(ReservationCreationResult.Created, result);
        Assert.NotNull(savedReservation);
        Assert.NotEqual(Guid.Empty, savedReservation.Id);
        Assert.Equal(userId, savedReservation.UserId);
        Assert.Equal(chargerId, savedReservation.ChargerId);
        Assert.Equal(startsAtUtc, savedReservation.StartsAtUtc);
        Assert.Equal(endsAtUtc, savedReservation.EndsAtUtc);
        Assert.Equal(DateTimeKind.Utc, savedReservation.StartsAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, savedReservation.EndsAtUtc.Kind);
        Assert.Equal(new ReservationResponse(savedReservation.Id, chargerId, startsAtUtc, endsAtUtc), reservation);
    }
}
