using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.DTO;
using ComputerServiceNetwork.Extensions;
using ComputerServiceNetwork.Logic.Abstractions;

namespace ComputerServiceNetwork.Logic {
    public class NetworkManager :  INetworkService{
        private readonly IRepository<ServiceCenter> _centerRepo;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<User> _userRepo;

        public NetworkManager(
            IRepository<ServiceCenter> centerRepo,
            IRepository<Order> orderRepo,
            IRepository<User> userRepo) {
            _centerRepo = centerRepo;
            _orderRepo = orderRepo;
            _userRepo = userRepo;
        }

        public void RegisterOrder(Order order) {
            if (order.LaborCost < 0)
                throw new ArgumentException("Labor cost cannot be negative.");
            _orderRepo.Add(order);
        }

        public List<OrderDto> GetAllOrderDtos() {
            return _orderRepo.GetAll()
                .Select(o => new OrderDto {
                    Id = o.Id,
                    ClientName = o.Client?.FullName ?? "Unknown",
                    TechnicianName = o.Technician?.FullName ?? "Unassigned",
                    DeviceModel = o.Device?.Model ?? "Unknown Device",
                    Status = o.Status.ToString(),
                    TotalCost = o.CalculateTotal(),
                    CreatedAt = o.CreatedAt
                })
                .OrderByDescending(dto => dto.CreatedAt)
                .ToList();
        }

        public decimal GetAverageOrderCost() {
            var orders = _orderRepo.GetAll().ToList();
            return orders.Any() ? orders.Average(o => o.CalculateTotal()) : 0m;
        }

        public decimal GetCompletedTotalRevenue() {
            return _orderRepo.GetAll().OnlyCompleted().TotalRevenue();
        }

        public List<TechnicianStatsDto> GetTechnicianStatistics() {
            var technicians = _userRepo.GetAll().OfType<Technician>();
            var orders = _orderRepo.GetAll().ToList();

            return technicians.Select(tech => {
                var techOrders = orders.Where(o => o.Technician?.Id == tech.Id).ToList();
                return new TechnicianStatsDto {
                    TechnicianId = tech.Id,
                    FullName = tech.FullName,
                    Specialization = tech.Specialization,
                    IsBusy = tech.IsBusy,
                    CompletedOrdersCount = techOrders.OnlyCompleted().Count(),
                    TotalRevenue = techOrders.TotalRevenue()
                };
            }).ToList();
        }

        public List<string> GenerateGlobalReport() {
            var items = new List<IReportable>();
            items.AddRange(_centerRepo.GetAll());
            items.AddRange(_orderRepo.GetAll());
            return items.Select(i => i.GetReportLine()).ToList();
        }
    }
}