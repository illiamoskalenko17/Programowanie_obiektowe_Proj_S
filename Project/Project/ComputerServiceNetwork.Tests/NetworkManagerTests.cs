using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.Logic.Abstractions;

namespace ComputerServiceNetwork.Tests
{
    public class NetworkManagerTests
    {
        private readonly INetworkService _networkService;
        private readonly ServiceNetworkDbContext _context;

        public NetworkManagerTests(INetworkService networkService, ServiceNetworkDbContext context)
        {
            _networkService = networkService;
            _context = context;
            _context.SeedTestData();
        }

        [Fact]
        public void GetAverageOrderCost_ShouldReturnCorrectAverage()
        {
            // Act (Order 1 = 150 + 250 = 400; Order 2 = 200; Average = 300)
            var average = _networkService.GetAverageOrderCost();

            // Assert
            Assert.Equal(300m, average);
        }

        [Fact]
        public void GetCompletedTotalRevenue_ShouldSumOnlyClosedOrders()
        {
            // Act (Only Order 1 is Closed -> 400 PLN)
            var revenue = _networkService.GetCompletedTotalRevenue();

            // Assert
            Assert.Equal(400m, revenue);
        }

        [Fact]
        public void RegisterOrder_NegativeLaborCost_ShouldThrowArgumentException()
        {
            // Arrange
            var invalidOrder = new Order { LaborCost = -50m };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _networkService.RegisterOrder(invalidOrder));
        }

        [Fact]
        public void GetAllOrderDtos_ShouldMapEntitiesToFlatDtos()
        {
            // Act
            var dtos = _networkService.GetAllOrderDtos();

            // Assert
            Assert.Equal(2, dtos.Count);
            Assert.Contains(dtos, d => d.ClientName == "Jan Kowalski" && d.TotalCost == 400m);
        }
    }
}