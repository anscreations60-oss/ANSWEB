using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Services;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/admin/reports")]
[Authorize(Roles = "SuperAdmin,Admin,Staff")]
public class AdminReportsController : ControllerBase
{
    private readonly ReportService _reportService;
    private readonly ExcelService _excelService;
    private readonly PdfReportService _pdfService;
    private readonly ActivityLogService _logs;

    public AdminReportsController(
        ReportService reportService,
        ExcelService excelService,
        PdfReportService pdfService,
        ActivityLogService logs)
    {
        _reportService = reportService;
        _excelService = excelService;
        _pdfService = pdfService;
        _logs = logs;
    }

    [HttpGet("{reportType}")]
    public async Task<ActionResult<ReportResultDto>> GetReport(
        string reportType,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int? stateId,
        [FromQuery] int? cityId)
    {
        var result = await _reportService.GenerateReportAsync(reportType, fromDate, toDate, stateId, cityId);
        return Ok(result);
    }

    [HttpGet("{reportType}/excel")]
    public async Task<IActionResult> ExportExcel(
        string reportType,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int? stateId,
        [FromQuery] int? cityId)
    {
        var report = await _reportService.GenerateReportAsync(reportType, fromDate, toDate, stateId, cityId);
        var bytes = _excelService.ExportReportToExcel(report);
        await _logs.LogAsync("ExportReportExcel", "Report", reportType, $"Exported {report.ReportTitle} to Excel.");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{reportType}_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }

    [HttpGet("{reportType}/pdf")]
    public async Task<IActionResult> ExportPdf(
        string reportType,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int? stateId,
        [FromQuery] int? cityId)
    {
        var report = await _reportService.GenerateReportAsync(reportType, fromDate, toDate, stateId, cityId);
        var bytes = _pdfService.ExportReportToPdf(report);
        await _logs.LogAsync("ExportReportPdf", "Report", reportType, $"Exported {report.ReportTitle} to PDF.");
        return File(bytes, "application/pdf", $"{reportType}_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }
}
