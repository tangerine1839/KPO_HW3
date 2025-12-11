using Contracts.Models;
using FileAnalysisService.Repositories;
using FileAnalysisService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysisService;

[ApiController]
[Route("api/analysis")]
public sealed class AnalysisController : ControllerBase
{
    private readonly IPlagiarismService _service;
    private readonly IAnalysisReportRepository _repository;

    public AnalysisController(IPlagiarismService service, IAnalysisReportRepository repository)
    {
        _service = service;
        _repository = repository;
    }

    [HttpGet("analysis")]
    public async Task<ActionResult<AnalysisReportDto>> Analyze([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        var report = await _service.AnalyzeAsync(id, cancellationToken);
        return Ok(report);
    }

    [HttpGet("get")]
    public async Task<ActionResult<AnalysisReportDto>> GetReport([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        var report = await _repository.GetByWorkIdAsync(id, cancellationToken);
        if (report == null) return NotFound();
        return Ok(report);
    }
    
    [HttpGet("assignment/{assignmentId}")]
    public async Task<ActionResult<List<AnalysisReportDto>>> GetByAssignment([FromRoute] string assignmentId, CancellationToken cancellationToken)
    {
        var reports = await _repository.GetByAssignmentAsync(assignmentId, cancellationToken);
        return Ok(reports);
    }
}