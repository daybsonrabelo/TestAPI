using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestAPI.Application.Response;

namespace TestAPI.Application.Interfaces
{
    public interface IReportService
    {
        Task<List<ReportResponse>> GetReportsByStatus(string status);
        Task<bool> CreateReport(DTO.CreateReportDTO request);
    }
}
