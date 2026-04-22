using SupermarketManagement.Data;

namespace SupermarketManagement.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly SupermarketContext _context;

        public InventoryService(SupermarketContext context)
        {
            _context = context;
        }
    }
}

