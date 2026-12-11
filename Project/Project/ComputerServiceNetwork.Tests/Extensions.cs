using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;

namespace ComputerServiceNetwork.Tests
{
    public static class Extensions
    {
        public static void SeedTestData(this ServiceNetworkDbContext context)
        {
            if (context.Users.Any()) return;

            var client = new Client { FullName = "Jan Kowalski", Phone = "500-100-200", Email = "jan@mail.pl" };
            var tech1 = new Technician { FullName = "Piotr Nowak", Specialization = "Laptops", Phone = "500-200-300", Email = "piotr@service.pl" };
            var tech2 = new Technician { FullName = "Anna Zielinska", Specialization = "GPU", Phone = "500-300-400", Email = "anna@service.pl" };

            context.Users.AddRange(client, tech1, tech2);

            var ram = new SparePart { Name = "DDR5", Price = 250m, QuantityInStock = 5 };

            context.Orders.AddRange(
                new Order
                {
                    Client = client,
                    Technician = tech1,
                    Device = new Device { Model = "Legion 5", SerialNumber = "SN001", Type = DeviceType.Laptop, IssueDescription = "Test 1" },
                    LaborCost = 150m,
                    Status = OrderStatus.Closed,
                    UsedParts = new List<SparePart> { ram }
                },
                new Order
                {
                    Client = client,
                    Technician = tech2,
                    Device = new Device { Model = "RTX 4060", SerialNumber = "SN002", Type = DeviceType.GPU, IssueDescription = "Test 2" },
                    LaborCost = 200m,
                    Status = OrderStatus.InProgress
                }
            );

            context.SaveChanges();
        }
    }
}