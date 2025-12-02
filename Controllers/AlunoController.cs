using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using P2plataformadessistemas.Data;
using P2plataformadessistemas.Models;

namespace P2plataformadessistemas.Controllers
{
    [ApiController]
    [Route("api/alunos")] // plural para facilitar
    public class AlunoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlunoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/alunos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aluno>>> GetAlunos()
        {
            return Ok(await _context.Alunos.ToListAsync());
        }

        // GET: api/alunos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Aluno>> GetAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
                return NotFound();

            return Ok(aluno);
        }

        // POST: api/alunos
        [HttpPost]
        public async Task<ActionResult<Aluno>> PostAluno(AlunoDTO alunoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var aluno = new Aluno
            {
                Nome = alunoDto.Nome,
                Email = alunoDto.Email,
                DataNascimento = alunoDto.DataNascimento,
                Ativo = alunoDto.Ativo
            };

            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAluno), new { id = aluno.Id }, aluno);
        }

        // PUT: api/alunos/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutAluno(int id, AlunoDTO alunoDto)
        {
            var alunoExistente = await _context.Alunos.FindAsync(id);
            if (alunoExistente == null)
                return NotFound();

            alunoExistente.Nome = alunoDto.Nome;
            alunoExistente.Email = alunoDto.Email;
            alunoExistente.DataNascimento = alunoDto.DataNascimento;
            alunoExistente.Ativo = alunoDto.Ativo;

            await _context.SaveChangesAsync();

            return Ok(alunoExistente);
        }

        // DELETE: api/alunos/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
                return NotFound();

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Aluno removido com sucesso" });
        }
    }
}
