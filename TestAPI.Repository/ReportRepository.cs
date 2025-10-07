using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestAPI.Application.RepositoryInterfaces;
using TestAPI.Domain.Models;

namespace TestAPI.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly APIDbContext _context;
        public ReportRepository(APIDbContext context) {
            _context = context;
        }

        public async Task<bool> CreateReport(Report report)
        {
            try
            {
                await _context.Reports.AddAsync(report);
                return true;
            } catch (Exception e)
            {
                return false;
            }
        }

        public async Task<List<Report>> GetReportsByStatus(string status)
        {
            var data = await _context.Reports.FromSqlRaw($"EXEC GetReportsByStatus @p0", status).ToListAsync();
            return data;
        }
    }
}
