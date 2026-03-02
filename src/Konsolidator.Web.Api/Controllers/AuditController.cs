using Konsolidator.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Konsolidator.Web.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase {
  private readonly IDataService _dataService;

  public AuditController(IDataService dataService) {
    _dataService = dataService;
  }

  [HttpGet("history")]
  public IActionResult GetHistory() {
    try {
      var jobs = _dataService.GetJobs();
      return Ok(jobs);
    } catch (Exception ex) {
      Serilog.Log.Error(ex, "Error fetching audit history");
      return StatusCode(500, "Internal server error while retrieving history.");
    }
  }
}
