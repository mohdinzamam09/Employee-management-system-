using EmsApi.Dtos;
using EmsApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmsApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _svc;
    public ReportsController(IReportService svc) => _svc = svc;

    [HttpGet("performance")]
    public async Task<ActionResult<List<PerformanceDto>>> Performance() => Ok(await _svc.GetPerformanceAsync());

    [HttpGet("performance/export")]
    public async Task<IActionResult> Export() =>
        File(await _svc.ExportPerformanceCsvAsync(), "text/csv", "employee-performance.csv");
}
