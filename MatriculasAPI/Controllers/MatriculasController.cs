using Matriculas.DTOs.Matricula;
using Matriculas.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Matriculas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class MatriculasController : ControllerBase
    {
        private static List<Aluno> alunos = new()
        {
            new Aluno { Id = 1, Nome = "João" },
            new Aluno { Id = 2, Nome = "Maria" }
        };

        private static List<Disciplina> disciplinas = new()
        {
            new Disciplina { Id = 1, Nome = "Matemática" },
            new Disciplina { Id = 2, Nome = "História" }
        };

        private static List<Matricula> matriculas = new()
        {
            new Matricula{Id=100,Aluno=new Aluno{Id = 2, Nome = "Maria"},Disciplina=new Disciplina{Id = 2, Nome = "História"} },
            new Matricula{Id=200,Aluno=new Aluno{Id = 1, Nome = "João"},Disciplina=new Disciplina{Id = 2, Nome = "História"} }
        };

        [HttpPost]
        public IActionResult MatricularAluno([FromBody] MatriculaCriarRequest request)
        {
            try
            {
                Matricula m = new Matricula() {
                    Aluno=new Aluno { Id=request.AlunoId},
                    Disciplina=new Disciplina { Id=request.DisciplinaId}
                };
                //m.Aluno = new Aluno();
                //m.Aluno.Id = request.AlunoId;
                //m.Disciplina = new Disciplina();   
                //m.Disciplina.Id = request.DisciplinaId;

                //busca do Matricula se não existe
                matriculas.Add(m);

                return Created();
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: "Erro",
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Erro interno no servidor"
                );
            }
        }

        [HttpGet]
        public IActionResult ObterTodos()
        {
            RespostaPadrao r = new RespostaPadrao();
            try
            {
                if (matriculas.Count == 0)
                {
                    r.sucesso = false;
                    r.erro= $"Matriculas não encontradas.";
                    return NotFound();
                }
                    
                r.sucesso = true;
                r.dados = matriculas;
                return Ok(r);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: "Erro",
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Erro interno no servidor"
                );

            }
        }

        [HttpGet("aluno/{id}")]
        public IActionResult BuscarMatricula(int id)
        {
            RespostaPadrao r = new RespostaPadrao();
            try
            {
                var matricula = matriculas.Find(a => a.Aluno.Id == id);
                if (matricula == null)
                {
                    r.sucesso = false;
                    r.erro = $"Matricula do aluno {id} não encontrada.";
                    return NotFound(r);
                }

                r.sucesso = true;
                r.dados = matricula;
                return Ok(r);
            }
            catch (Exception ex) {
                return Problem(
                    detail: "Erro",
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Erro interno no servidor"
                );
            }
        }

        [HttpGet("disciplina/{id}")]
        public IActionResult BuscarAlunos(int id)
        {
            RespostaPadrao r = new RespostaPadrao();
            try
            {
                //var alunos = matriculas.FindAll(a => a.Disciplina.Id == id);
                var alunos = matriculas.FindAll(a => a.Disciplina.Id == id).Select(a => a.Aluno).ToList();
                if (alunos.Count==0)
                {
                    r.sucesso = false;
                    r.erro = $"Alunos na disciplina {id} não encontrados.";
                    return NotFound(r);
                }
                r.sucesso = true;
                r.dados = alunos;
                return Ok(r);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: "Erro",
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Erro interno no servidor"
                );
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            RespostaPadrao r = new RespostaPadrao();
            try
            {
                var matricula = matriculas.Find(B => B.Id == id);
                if (matricula == null)
                {
                    r.sucesso = false;
                    r.erro = $"Matricula {id} não encontrada.";
                    return NotFound(r);
                }
                r.sucesso = true;
                r.dados = matricula;
                //var removidos=matricula.RemoveAll(a => a.Id == id);
                return Ok(r);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: "Erro",
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Erro interno no servidor"
                );
            }
        }
    }
}
