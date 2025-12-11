using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Contracts;

namespace FileAnalysisService.Data;

[Table("AnalysisReports")]
public class AnalysisReportEntity
{
    [Key]
    public Guid ReportId { get; set; }
    public Guid WorkId { get; set; }
    [Required]
    public string AssignmentId { get; set; } = string.Empty;
    public WorkStatus Status { get; set; }
    public bool IsPlagiarism { get; set; }
    public string Message { get; set; } = string.Empty;
}