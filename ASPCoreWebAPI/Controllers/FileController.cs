using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public FilesController(IWebHostEnvironment env)
    {
        _env = env;
    }

    private string GetUploadFolder()
    {
        return Path.Combine(_env.ContentRootPath, "Uploads");
    }

    // ===== Upload DTO =====
    public class FileUploadDto
    {
        public IFormFile File { get; set; }
    }

    // POST: /api/Files/upload
    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] FileUploadDto request)
    {
        var file = request.File;

        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var folder = GetUploadFolder();
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var filePath = Path.Combine(folder, file.FileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { fileName = file.FileName });
    }

    // GET: /api/Files/download?fileName=abc.pdf
    [HttpGet("download")]
    public IActionResult Download([FromQuery] string fileName)
    {
        var folder = GetUploadFolder();
        var filePath = Path.Combine(folder, fileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var bytes = System.IO.File.ReadAllBytes(filePath);
        return File(bytes, "application/pdf", fileName);
    }

    // GET: /api/Files/download-base64?fileName=abc.pdf
    [HttpGet("download-base64")]
    public IActionResult DownloadBase64([FromQuery] string fileName)
    {
        var folder = GetUploadFolder();
        var filePath = Path.Combine(folder, fileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var bytes = System.IO.File.ReadAllBytes(filePath);
        var base64 = Convert.ToBase64String(bytes); // PDF -> Base64 [web:242]

        return Ok(new
        {
            fileName = fileName,
            contentType = "application/pdf",
            base64Data = base64
        });
    }
}
