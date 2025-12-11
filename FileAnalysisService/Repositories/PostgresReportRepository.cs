using Contracts.Models;
using FileAnalysisService.Data;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Repositories;

public sealed class PostgresReportRepository : IAnalysisReportRepository
{
    private readonly AnalysisDbContext _context;

    public PostgresReportRepository(AnalysisDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(AnalysisReportEntity entity, CancellationToken cancellationToken)
    {
        _context.Reports.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<AnalysisReportDto>> GetByAssignmentAsync(string assignmentId, CancellationToken cancellationToken)
    {
        return await _context.Reports.AsNoTracking()
            .Where(r => r.AssignmentId == assignmentId)
            .Select(r => MapToDto(r))
            .ToListAsync(cancellationToken);
    }

    public async Task<AnalysisReportDto?> GetByWorkIdAsync(Guid workId, CancellationToken cancellationToken)
    {
        var entity = await _context.Reports.AsNoTracking().FirstOrDefaultAsync(r => r.WorkId == workId, cancellationToken);
        return entity == null ? null : MapToDto(entity);
    }

    private static AnalysisReportDto MapToDto(AnalysisReportEntity r)
    {
        return new AnalysisReportDto
        {
            ReportId = r.ReportId,
            WorkId = r.WorkId,
            AssignmentId = r.AssignmentId,
            Status = r.Status,
            IsPlagiarism = r.IsPlagiarism,
            Message = r.Message
        };
    }
}