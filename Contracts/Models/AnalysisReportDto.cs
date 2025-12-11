
namespace Contracts.Models;

public sealed class AnalysisReportDto
{
    public Guid ReportId { get; set; }
    public Guid WorkId { get; set; }
    public string AssignmentId { get; set; } = string.Empty;
    public WorkStatus Status { get; set; }
    public bool IsPlagiarism { get; set; }
    public string Message { get; set; } = string.Empty;
}