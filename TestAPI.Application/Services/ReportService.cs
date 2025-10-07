using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestAPI.Application.DTO;
using TestAPI.Application.Interfaces;
using TestAPI.Application.RepositoryInterfaces;
using TestAPI.Application.Response;

namespace TestAPI.Application.Services
{
    public class ReportService: IReportService
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;
        public ReportService(IReportRepository reportRepository,
                             IMapper mapper) {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateReport(CreateReportDTO request)
        {
            var reportToCreate = _mapper.Map<Domain.Models.Report>(request);
            try
            {
                await _reportRepository.CreateReport(reportToCreate);
                return true;
            } catch(Exception e)
            {
                return false;
            }
        }

        public async Task<List<ReportResponse>> GetReportsByStatus(string status)
        {
            var reports = await _reportRepository.GetReportsByStatus(status);
            var result = _mapper.Map<List<ReportResponse>>(reports);
            return result;
        }
    }
}
