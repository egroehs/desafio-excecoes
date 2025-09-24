using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System.Security;

namespace desafio_exceções.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilesController : ControllerBase
    {
        private const string DefaultDir = "Files";
        private const string DefaultContentType = "application/octet-stream";

        private readonly string _basePath;
        private readonly FileExtensionContentTypeProvider _contentTypeProvider;

        public FilesController(IWebHostEnvironment environment)
        {
            _basePath = Path.Combine(environment.ContentRootPath, DefaultDir);

            _contentTypeProvider = new FileExtensionContentTypeProvider();
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download(string? fileName)
        {
            
                if (string.IsNullOrWhiteSpace(fileName))
                    return BadRequest("É necessário informar o nome do arquivo.");

                
                var filePath = Path.Combine(_basePath, fileName);

                if (!System.IO.File.Exists(filePath))
                    return NotFound($"Arquivo \"{fileName}\" não encontrado.");

                if (!_contentTypeProvider.TryGetContentType(fileName, out string? contentType))
                    contentType = DefaultContentType;

                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

                return File(fileBytes, contentType, fileName);
             
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Nenhum arquivo enviado.");

            if (!Directory.Exists(_basePath))
                    Directory.CreateDirectory(_basePath);

            var filePath = Path.Combine(_basePath, file?.FileName);

            if (System.IO.File.Exists(filePath))
                return Conflict($"Arquivo \"{file.FileName}\" já existe no servidor.");


            using (var fileStream = new FileStream(filePath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(fileStream);
                }

                return Ok($"Arquivo \"{file.FileName}\" enviado com sucesso!");             
        }
    }
}
