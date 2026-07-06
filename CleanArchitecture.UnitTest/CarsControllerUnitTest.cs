using CleanArchitecture.Application.Features.CarFeatures.Commands.CreateCar;
using CleanArchitecture.Domain.DTOs;
using CleanArchitecture.Presentation.Controllers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;

namespace CleanArchitecture.UnitTest
{
    public class CarsControllerUnitTest
    {
        [Fact]
        public async Task Create_ReturnsOkResult_WhenRequestIsValid()
        {
            //Arrange - tanýmlamalarý içerir
            var mediatorMock = new Mock<IMediator>();
            CreateCarCommand createCarCommand = new(
                "Toyota", "Corolla", 5000);
            MessageResponse response = new("Araç baþarýyla kaydedildi!");
            CancellationToken cancellationToken = new();

            // metodu gönderip cevaplattýrýyoruz
            mediatorMock.Setup(m => m.Send(createCarCommand, cancellationToken))
                .ReturnsAsync(response);

            CarsController carsController = new(mediatorMock.Object);

            //Act - iþlemin sonucu bir deðiþkene atanýr
            var result = await carsController.Create(createCarCommand, cancellationToken);

            //Assert - sonucun kontrol edildiði yerdir
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<MessageResponse>(okResult.Value);

            Assert.Equal(response, returnValue);
            mediatorMock.Verify(m => m.Send(createCarCommand, cancellationToken), Times.Once);
        }
    }
}