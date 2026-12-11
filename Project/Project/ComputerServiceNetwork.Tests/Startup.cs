using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.Logic;
using ComputerServiceNetwork.Logic.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerServiceNetwork.Tests
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ServiceNetworkDbContext>(options =>
                options.UseInMemoryDatabase("ComputerServiceTestDb"));

            services.AddScoped<IRepository<ServiceCenter>, EfRepository<ServiceCenter>>();
            services.AddScoped<IRepository<Order>, OrderEfRepository>();
            services.AddScoped<IRepository<User>, EfRepository<User>>();
            services.AddScoped<INetworkService, NetworkManager>();
        }
    }
}