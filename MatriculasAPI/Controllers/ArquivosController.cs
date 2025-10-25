using Matriculas.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace MatriculasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArquivosController : ControllerBase
    {

        private readonly string _caminhoUpload = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        [HttpPost("upload")]
        public async Task<IActionResult> UploadArquivo(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("Nenhum arquivo");
            Directory.CreateDirectory(_caminhoUpload);
            foreach (var file in files)
            {
                double tamanhoEmMb = file.Length / (1024.0 * 1024.0);

                if (tamanhoEmMb > 5)
                    return BadRequest($"Arquivo {file.FileName} maior que 5 MB.");
                if(!(file.FileName.EndsWith(".jpg") || file.FileName.EndsWith(".png") || file.FileName.EndsWith(".pdf")))
                    return BadRequest($"Extensão {file.FileName} de Arquivo invalido.");

                var caminho = Path.Combine(_caminhoUpload, file.FileName);
                var stream = new FileStream(caminho, FileMode.Create);
                await file.CopyToAsync(stream);
                stream.Close();

            }

            return Ok(new { msg = "Arquivos enviados com sucesso!" });
        }

        [HttpGet("listar")]
        public IActionResult ListarTodos()
        {
            RespostaPadrao r = new RespostaPadrao();
            if (!Directory.Exists(_caminhoUpload))
                return NotFound("Pasta de uploads não existe.");
            var arquivos=Directory.GetFiles(_caminhoUpload).Select(f=>Path.GetFileName(f)).ToList();

            if(arquivos.Count == 0)
                return NotFound("Nenhum arquivo encontrado");

            r.sucesso = true;
            r.dados = arquivos;
            return Ok(r);
        }


        [HttpGet("download/{nomeArquivo}")]
        public IActionResult Download(string nomeArquivo)
        {
            var caminho=Path.Combine(_caminhoUpload, nomeArquivo);
            if (!System.IO.File.Exists(caminho))
            {
                return NotFound($"Arquivo {nomeArquivo} não encontrado");
            }
            var contentType = "application/octet-stream";

            var bytes = System.IO.File.ReadAllBytes(caminho);

            return File(bytes, contentType, nomeArquivo);
        }

        [HttpDelete("deletar/{nomeArquivo}")]
        public IActionResult DeletarArquivo(string nomeArquivo)
        {
            var caminho = Path.Combine(_caminhoUpload, nomeArquivo);
            if (!System.IO.File.Exists(caminho))
            {
                return NotFound($"Arquivo {nomeArquivo} não encontrado");
            }
            System.IO.File.Delete(caminho);

            return Ok(new { msg=$"Arquivo {nomeArquivo} excluído com sucesso!" });

        }
    }
}
