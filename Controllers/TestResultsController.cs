using Microsoft.AspNetCore.Mvc;

namespace million_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestResultsController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public TestResultsController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    /// <summary>
    /// Obtiene información sobre los resultados de tests disponibles
    /// </summary>
    [HttpGet("info")]
    public IActionResult GetTestResultsInfo()
    {
        var testResultsPath = Path.Combine(_environment.WebRootPath, "test-results");
        
        if (!Directory.Exists(testResultsPath))
        {
            return NotFound(new
            {
                message = "No se encontraron resultados de tests",
                available = false
            });
        }

        var indexFile = Path.Combine(testResultsPath, "index.html");
        var hasReport = System.IO.File.Exists(indexFile);

        var response = new
        {
            message = "Resultados de tests disponibles",
            available = hasReport,
            reportUrl = hasReport ? "/test-results/index.html" : null,
            directAccessUrl = hasReport ? $"{Request.Scheme}://{Request.Host}/test-results/" : null,
            generatedAt = hasReport ? System.IO.File.GetCreationTime(indexFile) : (DateTime?)null,
            files = Directory.GetFiles(testResultsPath, "*.html", SearchOption.AllDirectories)
                     .Select(f => Path.GetRelativePath(testResultsPath, f))
                     .ToArray()
        };

        return Ok(response);
    }

    /// <summary>
    /// Redirige al reporte principal de cobertura
    /// </summary>
    [HttpGet("coverage")]
    public IActionResult RedirectToCoverageReport()
    {
        var testResultsPath = Path.Combine(_environment.WebRootPath, "test-results");
        var indexFile = Path.Combine(testResultsPath, "index.html");
        
        if (!System.IO.File.Exists(indexFile))
        {
            return NotFound(new { message = "Reporte de cobertura no encontrado" });
        }

        return Redirect("/test-results/index.html");
    }

    /// <summary>
    /// Obtiene métricas básicas de cobertura (si están disponibles)
    /// </summary>
    [HttpGet("metrics")]
    public IActionResult GetCoverageMetrics()
    {
        try
        {
            var testResultsPath = Path.Combine(_environment.WebRootPath, "test-results");
            var summaryFile = Path.Combine(testResultsPath, "Summary.htm");
            
            if (!System.IO.File.Exists(summaryFile))
            {
                return NotFound(new { message = "Métricas de cobertura no disponibles" });
            }

            // Leer y parsear métricas básicas del archivo HTML de resumen
            var content = System.IO.File.ReadAllText(summaryFile);
            
            // Esta es una implementación básica - se podría mejorar con un parser HTML real
            var metrics = new
            {
                available = true,
                reportGeneratedAt = System.IO.File.GetCreationTime(summaryFile),
                note = "Para ver métricas detalladas, visite el reporte completo en /test-results/",
                fullReportUrl = "/test-results/index.html"
            };

            return Ok(metrics);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener métricas", error = ex.Message });
        }
    }
}