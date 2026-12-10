using System.Security.Claims;
using EnergyMix.Api.Controllers;
using EnergyMix.Api.DTOs.Requests;
using EnergyMix.Api.Entities;
using EnergyMix.Api.Interfaces;
using EnergyMix.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Moq;

namespace EnergyMix.Tests.Controllers;

public class ReservationControllerTests
{
    [Theory]
    [InlineData(ReservationCreationResult.TimeConflict, StatusCodes.Status409Conflict)]
    [InlineData(ReservationCreationResult.ChargerNotFound, StatusCodes.Status404NotFound)]
    public async Task CreateReservation_ShouldReturnExpectedStatus_WhenChargerCannotBeReserved(ReservationCreationResult result, int statusCode)
    {
        var userId = Guid.NewGuid();
        var repository = new Mock<IReservationRepository>();
        repository.Setup(repo => repo.CreateReservationAsync(It.IsAny<ReservationEntity>())).ReturnsAsync(result);
        var controller = CreateController(repository.Object, userId);
        var request = new CreateReservationRequest(Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 2);

        var response = Assert.IsAssignableFrom<IStatusCodeActionResult>(await controller.CreateReservation(request));

        Assert.Equal(statusCode, response.StatusCode);
    }

    [Theory]
    [InlineData(true, StatusCodes.Status204NoContent)]
    [InlineData(false, StatusCodes.Status404NotFound)]
    public async Task DeleteReservation_ShouldUseAuthenticatedUserId(bool deleted, int statusCode)
    {
        var userId = Guid.NewGuid();
        var reservationId = Guid.NewGuid();
        var repository = new Mock<IReservationRepository>();
        repository.Setup(repo => repo.DeleteReservationAsync(reservationId, userId)).ReturnsAsync(deleted);
        var controller = CreateController(repository.Object, userId);

        var response = Assert.IsAssignableFrom<IStatusCodeActionResult>(await controller.DeleteReservation(reservationId));

        Assert.Equal(statusCode, response.StatusCode);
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
