using ApiGateway.Services;
using Contracts;
using Contracts.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway;

public class UploadWorkForm
{
    public IFormFile File { get; set; } = null!;
    public string StudentId { get; set; } = string.Empty;
    public string AssignmentId { get; set; } = string.Empty;
}

[ApiController]
[Route("api/works")]
public sealed class WorksController : ControllerBase
{
    private readonly IWorksService _worksService;

    public WorksController(IWorksService worksService)
    {
        _worksService = worksService;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<SubmitWorkResponse>> Upload(
        [FromForm] UploadWorkForm form,
        CancellationToken cancellationToken)
    {
        if (form.File == null || form.File.Length == 0) return BadRequest("No file");

        using var ms = new MemoryStream();
        await form.File.CopyToAsync(ms, cancellationToken);

        var request = new StoreFileRequest
        {
            StudentId = form.StudentId,
            AssignmentId = form.AssignmentId,
            FileName = form.File.FileName,
            Content = ms.ToArray()
        };

        var response = await _worksService.SubmitAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("download")]
    public async Task<IActionResult> Download([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        var fileDto = await _worksService.GetFileAsync(id, cancellationToken);
        if (fileDto == null) return NotFound();
        return File(fileDto.Content, "application/octet-stream", fileDto.FileName);
    }

    // Отчет по конкретной работе конкретного студента
    [HttpGet("{workId:guid}/reports")]
    public async Task<ActionResult<AnalysisReportDto>> GetReport([FromRoute] Guid workId, CancellationToken cancellationToken)
    {
        var report = await _worksService.GetReportByWorkIdAsync(workId, cancellationToken);
        if (report == null) return NotFound("Report not found");
        return Ok(report);
    }

    // Отчеты по всем студентам, которые сдали некоторую работу
    [HttpGet("assignment/{assignmentId}/reports")]
    public async Task<ActionResult<List<AnalysisReportDto>>> GetReportsByAssignment([FromRoute] string assignmentId, CancellationToken cancellationToken)
    {
        var reports = await _worksService.GetReportsByAssignmentAsync(assignmentId, cancellationToken);
        return Ok(reports);
    }
}
