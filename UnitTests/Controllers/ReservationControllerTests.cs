using System.Security.Claims;
using Application.Interfaces;
using Application.Exceptions;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApi.Controllers;
using WebApi.DTOs.Requests;

namespace UnitTests.Controllers;

public class ReservationControllerTests
{
    [Theory]
    [InlineData(ReservationCreationResult.TimeConflict, typeof(ConflictException), "Charger is already reserved for this time.")]
    [InlineData(ReservationCreationResult.ChargerNotFound, typeof(NotFoundException), "Charger not found.")]
    public async Task CreateReservation_ShouldThrowExpectedException_WhenChargerCannotBeReserved(ReservationCreationResult result, Type exceptionType, string message)
    {
        var userId = Guid.NewGuid();
        var repository = new Mock<IReservationRepository>();
        repository.Setup(repo => repo.CreateReservationAsync(It.IsAny<ReservationEntity>())).ReturnsAsync(result);
        var controller = CreateController(repository.Object, userId);
        var request = new CreateReservationRequest(Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 2);

        var exception = await Assert.ThrowsAsync(exceptionType, () => controller.CreateReservation(request));

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public async Task DeleteReservation_ShouldReturnNoContentForAuthenticatedOwner()
    {
        var userId = Guid.NewGuid();
        var reservationId = Guid.NewGuid();
        var repository = new Mock<IReservationRepository>();
        repository.Setup(repo => repo.DeleteReservationAsync(reservationId, userId)).ReturnsAsync(true);
        var controller = CreateController(repository.Object, userId);

        var response = await controller.DeleteReservation(reservationId);

        Assert.IsType<NoContentResult>(response);
        repository.Verify(repo => repo.DeleteReservationAsync(reservationId, userId), Times.Once);
    }

    [Fact]
    public async Task DeleteReservation_ShouldThrowWhenReservationIsMissingForTheAuthenticatedUser()
    {
        var userId = Guid.NewGuid();
        var reservationId = Guid.NewGuid();
        var repository = new Mock<IReservationRepository>(MockBehavior.Strict);
        repository.Setup(repo => repo.DeleteReservationAsync(reservationId, userId)).ReturnsAsync(false);
        var controller = CreateController(repository.Object, userId);

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => controller.DeleteReservation(reservationId));

        Assert.Equal("Reservation not found.", exception.Message);
        repository.Verify(repo => repo.DeleteReservationAsync(reservationId, userId), Times.Once);
    }

    private static ReservationController CreateController(IReservationRepository repository, Guid userId)
    {
        var identity = new ClaimsIdentity([new Claim("userId", userId.ToString())], "test");
        return new ReservationController(new ReservationService(repository))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            }
        };
    }
}
