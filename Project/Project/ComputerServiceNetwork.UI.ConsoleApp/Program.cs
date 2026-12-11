using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.Logic;
using ComputerServiceNetwork.Logic.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerServiceNetwork.UI.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var services = new ServiceCollection();
            ConfigureServices(services);
            using var serviceProvider = services.BuildServiceProvider();

            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ServiceNetworkDbContext>();
            var userRepo = scope.ServiceProvider.GetRequiredService<IRepository<User>>();
            var centerRepo = scope.ServiceProvider.GetRequiredService<IRepository<ServiceCenter>>();
            var manager = scope.ServiceProvider.GetRequiredService<INetworkService>();

            if (!userRepo.GetAll().Any())
            {
                Console.WriteLine("Baza danych jest pusta. Dodawanie danych początkowych do SQL Server...\n");

                var client1 = new Client { FullName = "Jan Kowalski", Phone = "500-100-200", Email = "jan@mail.pl" };
                var tech1 = new Technician { FullName = "Piotr Nowak", Specialization = "Laptopy i GPU", Phone = "500-200-300", Email = "piotr@service.pl" };
                var tech2 = new Technician { FullName = "Anna Zielińska", Specialization = "Płyty główne", IsBusy = true, Phone = "500-300-400", Email = "anna@service.pl" };

                userRepo.Add(client1);
                userRepo.Add(tech1);
                userRepo.Add(tech2);

                var center = new ServiceCenter { City = "Częstochowa", Address = "al. NMP 15" };
                center.Staff.AddRange(new[] { tech1, tech2 });
                centerRepo.Add(center);

                var ram = new SparePart { Name = "DDR5 16GB", Price = 250m, QuantityInStock = 2 };
                var ssd = new SparePart { Name = "NVMe 1TB", Price = 320m, QuantityInStock = 10 };

                manager.RegisterOrder(new Order
                {
                    Client = client1,
                    Technician = tech1,
                    Device = new Device { Model = "Lenovo Legion 5", SerialNumber = "SN998877", Type = DeviceType.Laptop, IssueDescription = "Przegrzewanie się" },
                    LaborCost = 150m,
                    Status = OrderStatus.Closed,
                    CompletedAt = DateTime.Now,
                    UsedParts = new List<SparePart> { ram }
                });

                manager.RegisterOrder(new Order
                {
                    Client = client1,
                    Technician = tech2,
                    Device = new Device { Model = "RTX 4060", SerialNumber = "SN112233", Type = DeviceType.GPU, IssueDescription = "Brak obrazu" },
                    LaborCost = 200m,
                    Status = OrderStatus.InProgress,
                    UsedParts = new List<SparePart> { ssd }
                });
            }
            else
            {
                Console.WriteLine("Dane zostały pomyślnie wczytane z bazy SQL Server!\n");
            }

            Console.WriteLine("=== ZLECENIA (DTO) ===");
            foreach (var dto in manager.GetAllOrderDtos())
            {
                Console.WriteLine($"#{dto.Id} | {dto.DeviceModel} | Klient: {dto.ClientName} | Technik: {dto.TechnicianName} | {dto.TotalCost} PLN [{dto.Status}]");
            }

            Console.WriteLine("\n=== STATYSTYKI TECHNIKÓW (DTO) ===");
            foreach (var stat in manager.GetTechnicianStatistics())
            {
                Console.WriteLine($"{stat.FullName} ({stat.Specialization}): Ukończone={stat.CompletedOrdersCount}, Przychód={stat.TotalRevenue} PLN");
            }

            Console.WriteLine($"\nŚredni koszt zlecenia: {manager.GetAverageOrderCost():F2} PLN");
            Console.WriteLine($"Przychód z ukończonych zleceń: {manager.GetCompletedTotalRevenue():F2} PLN");
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ServiceNetworkDbContext>(options =>
                options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ComputerServiceNetworkDb;Trusted_Connection=True;TrustServerCertificate=True;"));

            services.AddScoped<IRepository<ServiceCenter>, EfRepository<ServiceCenter>>();
            services.AddScoped<IRepository<Order>, OrderEfRepository>();
            services.AddScoped<IRepository<User>, EfRepository<User>>();
            services.AddScoped<INetworkService, NetworkManager>();
        }
    }
}