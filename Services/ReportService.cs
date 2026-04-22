using SupermarketManagement.Data;

namespace SupermarketManagement.Services
{
    public class ReportService : IReportService
    {
        private readonly SupermarketContext _context;

        public ReportService(SupermarketContext context)
        {
            _context = context;
        }
    }
}

