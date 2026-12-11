using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.DTO;

namespace ComputerServiceNetwork.Logic.Abstractions
{
    public interface INetworkService
    {
        void RegisterOrder(Order order);
        List<OrderDto> GetAllOrderDtos();
        decimal GetAverageOrderCost();
        decimal GetCompletedTotalRevenue();
        List<TechnicianStatsDto> GetTechnicianStatistics();
        List<string> GenerateGlobalReport();
    }
}