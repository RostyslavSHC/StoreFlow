using Microsoft.AspNetCore.Mvc;
using StoreFlow.API.Controllers;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;
using Moq;

namespace StoreFlow.API.Test
{
    [TestClass]
    public class DealsControllerTests
    {
        private Mock<IDealService> _mockDealService = null!;
        private DealsController _mockDealsController = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockDealService = new Mock<IDealService>();
            _mockDealsController = new DealsController(_mockDealService.Object);
        }

        [TestMethod]
        public async Task GetAll_ReturnsOkResultWithDeals()
        {
            // Arrange
            var expectedDeals = new List<DealDto>
        {
            new() { DealId = 1 },
            new() { DealId = 2 }
        };
            _mockDealService.Setup(s => s.GetAllAsync()).ReturnsAsync(expectedDeals);

            // Act
            var result = await _mockDealsController.GetAll();

            // Assert
            var okResult = Assert.IsInstanceOfType<OkObjectResult>(result.Result);
            var actualDeals = Assert.IsInstanceOfType<List<DealDto>>(okResult.Value);
            Assert.AreEqual(expectedDeals.Count, actualDeals.Count);
            _mockDealService.Verify(s => s.GetAllAsync(), Times.Once);
        }

        [TestMethod]
        public async Task GetById_ReturnsOkResultWithDeal()
        {
            // Arrange
            var dealId = 1;
            var expectedDeal = new DealDto { DealId = dealId };
            _mockDealService.Setup(s => s.GetByIdAsync(dealId)).ReturnsAsync(expectedDeal);

            // Act
            var result = await _mockDealsController.GetById(dealId);

            // Assert
            var okResult = Assert.IsInstanceOfType<OkObjectResult>(result.Result);
            var actualDeal = Assert.IsInstanceOfType<DealDto>(okResult.Value);
            Assert.AreEqual(dealId, actualDeal.DealId);
            _mockDealService.Verify(s => s.GetByIdAsync(dealId), Times.Once);
        }

        [TestMethod]
        public async Task Create_ReturnsCreatedAtActionResultWithCreatedDeal()
        {
            // Arrange
            var createDto = new CreateDealDto();
            var createdDeal = new DealDto { DealId = 42 };
            _mockDealService.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdDeal);

            // Act
            var result = await _mockDealsController.Create(createDto);

            // Assert
            var createdResult = Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
            Assert.AreEqual(nameof(DealsController.GetById), createdResult.ActionName);
            Assert.AreEqual(42, createdResult.RouteValues?["dealId"]);
            var actualDeal = Assert.IsInstanceOfType<DealDto>(createdResult.Value);
            Assert.AreEqual(42, actualDeal.DealId);
            _mockDealService.Verify(s => s.CreateAsync(createDto), Times.Once);
        }

        [TestMethod]
        public async Task Update_ReturnsOkResultWithUpdatedDeal()
        {
            // Arrange
            var dealId = 5;
            var updateDto = new UpdateDealDto();
            var updatedDeal = new DealDto { DealId = dealId };
            _mockDealService.Setup(s => s.UpdateAsync(dealId, updateDto)).ReturnsAsync(updatedDeal);

            // Act
            var result = await _mockDealsController.Update(dealId, updateDto);

            // Assert
            var okResult = Assert.IsInstanceOfType<OkObjectResult>(result.Result);
            var actualDeal = Assert.IsInstanceOfType<DealDto>(okResult.Value);
            Assert.AreEqual(dealId, actualDeal.DealId);
            _mockDealService.Verify(s => s.UpdateAsync(dealId, updateDto), Times.Once);
        }

        [TestMethod]
        public async Task Delete_ReturnsNoContentResult()
        {
            // Arrange
            var dealId = 10;
            _mockDealService.Setup(s => s.DeleteAsync(dealId)).Returns(Task.CompletedTask);

            // Act
            var result = await _mockDealsController.Delete(dealId);

            // Assert
            Assert.IsInstanceOfType<NoContentResult>(result);
            _mockDealService.Verify(s => s.DeleteAsync(dealId), Times.Once);
        }
    }

}
