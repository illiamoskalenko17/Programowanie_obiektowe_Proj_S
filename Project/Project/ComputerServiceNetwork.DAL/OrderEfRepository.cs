using ComputerServiceNetwork.dataModel;
using Microsoft.EntityFrameworkCore;

namespace ComputerServiceNetwork.DAL
{
    public class OrderEfRepository : EfRepository<Order>
    {
        public OrderEfRepository(ServiceNetworkDbContext context) : base(context)
        {
        }

        public override IEnumerable<Order> GetAll()
        {
            return _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Technician)
                .Include(o => o.Device)
                .Include(o => o.UsedParts)
                .AsNoTracking()
                .ToList();
        }
    }
}