using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestAPI.Domain.Models;

namespace TestAPI.Application.RepositoryInterfaces
{
    public interface IReportRepository
    {
        Task<List<Report>> GetReportsByStatus(string status);
        Task<bool> CreateReport(Report report);
    }
}
