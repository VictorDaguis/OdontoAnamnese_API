using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdontoAnamnese_API.Data;
using OdontoAnamnese_API.Models;

namespace OdontoAnamnese_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnamnesasController : ControllerBase
    {
        private readonly AnamneseContext _context;
        private readonly ILogger<AnamnesasController> _logger;

        public AnamnesasController(AnamneseContext context, ILogger<AnamnesasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// GET: api/anamnesas
        /// Retorna todas as anamneses cadastradas no sistema.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Anamnese>>> GetAnamneses()
        {
            _logger.LogInformation("Buscando todas as anamneses");
            try
            {
                var anamneses = await _context.Anamneses
                    .OrderByDescending(a => a.DataPreenchimento)
                    .ToListAsync();
                return Ok(anamneses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar anamneses");
                return StatusCode(500, new { message = "Erro ao buscar anamneses", error = ex.Message });
            }
        }

        /// <summary>
        /// GET: api/anamnesas/{id}
        /// Retorna uma anamnese específica pelo ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Anamnese>> GetAnamnese(int id)
        {
            _logger.LogInformation($"Buscando anamnese com ID: {id}");
            try
            {
                var anamnese = await _context.Anamneses.FindAsync(id);

                if (anamnese == null)
                {
                    _logger.LogWarning($"Anamnese com ID {id} não encontrada");
                    return NotFound(new { message = "Anamnese não encontrada" });
                }

                return Ok(anamnese);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar anamnese com ID {id}");
                return StatusCode(500, new { message = "Erro ao buscar anamnese", error = ex.Message });
            }
        }

        /// <summary>
        /// POST: api/anamnesas
        /// Cria uma nova anamnese no sistema.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Anamnese>> CreateAnamnese([FromBody] Anamnese anamnese)
        {
            _logger.LogInformation("Criando nova anamnese");
            try
            {
                // Validações
                if (string.IsNullOrWhiteSpace(anamnese.NomeCompleto))
                {
                    return BadRequest(new { message = "Nome completo é obrigatório" });
                }

                if (anamnese.PacienteId <= 0)
                {
                    return BadRequest(new { message = "ID do paciente é obrigatório" });
                }

                if (anamnese.AlunoResponsavelId <= 0)
                {
                    return BadRequest(new { message = "ID do aluno responsável é obrigatório" });
                }

                // Definir datas
                anamnese.DataCriacao = DateTime.UtcNow;
                anamnese.DataPreenchimento = DateTime.UtcNow;
                anamnese.Status = "Pendente";

                _context.Anamneses.Add(anamnese);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Anamnese criada com sucesso. ID: {anamnese.Id}");
                return CreatedAtAction(nameof(GetAnamnese), new { id = anamnese.Id }, anamnese);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar anamnese");
                return StatusCode(500, new { message = "Erro ao criar anamnese", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT: api/anamnesas/{id}
        /// Atualiza uma anamnese existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnamnese(int id, [FromBody] Anamnese anamneseAtualizada)
        {
            _logger.LogInformation($"Atualizando anamnese com ID: {id}");
            try
            {
                var anamnese = await _context.Anamneses.FindAsync(id);

                if (anamnese == null)
                {
                    _logger.LogWarning($"Anamnese com ID {id} não encontrada para atualização");
                    return NotFound(new { message = "Anamnese não encontrada" });
                }

                // Atualizar campos
                anamnese.NomeCompleto = anamneseAtualizada.NomeCompleto ?? anamnese.NomeCompleto;
                anamnese.DataNascimento = anamneseAtualizada.DataNascimento != default ? anamneseAtualizada.DataNascimento : anamnese.DataNascimento;
                anamnese.Genero = anamneseAtualizada.Genero ?? anamnese.Genero;
                anamnese.Endereco = anamneseAtualizada.Endereco ?? anamnese.Endereco;
                anamnese.Telefone = anamneseAtualizada.Telefone ?? anamnese.Telefone;
                anamnese.Email = anamneseAtualizada.Email ?? anamnese.Email;
                anamnese.ContatoEmergencia = anamneseAtualizada.ContatoEmergencia ?? anamnese.ContatoEmergencia;
                anamnese.DoencasCronicas = anamneseAtualizada.DoencasCronicas ?? anamnese.DoencasCronicas;
                anamnese.Alergias = anamneseAtualizada.Alergias ?? anamnese.Alergias;
                anamnese.Medicamentos = anamneseAtualizada.Medicamentos ?? anamnese.Medicamentos;
                anamnese.CirugiasAnteriores = anamneseAtualizada.CirugiasAnteriores ?? anamnese.CirugiasAnteriores;
                anamnese.Fumante = anamneseAtualizada.Fumante;
                anamnese.ConsomeAlcool = anamneseAtualizada.ConsomeAlcool;
                anamnese.NivelAtividadeFisica = anamneseAtualizada.NivelAtividadeFisica ?? anamnese.NivelAtividadeFisica;
                anamnese.HistoricoOdontologico = anamneseAtualizada.HistoricoOdontologico ?? anamnese.HistoricoOdontologico;
                anamnese.TemMedoOdontologico = anamneseAtualizada.TemMedoOdontologico;
                anamnese.DescricaoMedoOdontologico = anamneseAtualizada.DescricaoMedoOdontologico ?? anamnese.DescricaoMedoOdontologico;
                anamnese.Status = anamneseAtualizada.Status ?? anamnese.Status;
                anamnese.Observacoes = anamneseAtualizada.Observacoes ?? anamnese.Observacoes;
                anamnese.DataUltimaAtualizacao = DateTime.UtcNow;

                // Se a anamnese foi aprovada, registrar o dentista aprovador
                if (anamneseAtualizada.Status == "Aprovada" && anamnese.Status != "Aprovada")
                {
                    anamnese.DataAprovacao = DateTime.UtcNow;
                    anamnese.DentistaAprovadorId = anamneseAtualizada.DentistaAprovadorId;
                }

                _context.Anamneses.Update(anamnese);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Anamnese com ID {id} atualizada com sucesso");
                return Ok(new { message = "Anamnese atualizada com sucesso", anamnese });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar anamnese com ID {id}");
                return StatusCode(500, new { message = "Erro ao atualizar anamnese", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE: api/anamnesas/{id}
        /// Deleta uma anamnese do sistema.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnamnese(int id)
        {
            _logger.LogInformation($"Deletando anamnese com ID: {id}");
            try
            {
                var anamnese = await _context.Anamneses.FindAsync(id);

                if (anamnese == null)
                {
                    _logger.LogWarning($"Anamnese com ID {id} não encontrada para deleção");
                    return NotFound(new { message = "Anamnese não encontrada" });
                }

                _context.Anamneses.Remove(anamnese);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Anamnese com ID {id} deletada com sucesso");
                return Ok(new { message = "Anamnese deletada com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao deletar anamnese com ID {id}");
                return StatusCode(500, new { message = "Erro ao deletar anamnese", error = ex.Message });
            }
        }

        /// <summary>
        /// GET: api/anamnesas/status/{status}
        /// Retorna todas as anamneses com um status específico.
        /// </summary>
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<Anamnese>>> GetAnamnesesByStatus(string status)
        {
            _logger.LogInformation($"Buscando anamneses com status: {status}");
            try
            {
                var anamneses = await _context.Anamneses
                    .Where(a => a.Status == status)
                    .OrderByDescending(a => a.DataPreenchimento)
                    .ToListAsync();

                return Ok(anamneses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar anamneses com status {status}");
                return StatusCode(500, new { message = "Erro ao buscar anamneses", error = ex.Message });
            }
        }

        /// <summary>
        /// GET: api/anamnesas/paciente/{pacienteId}
        /// Retorna todas as anamneses de um paciente específico.
        /// </summary>
        [HttpGet("paciente/{pacienteId}")]
        public async Task<ActionResult<IEnumerable<Anamnese>>> GetAnamnesesByPaciente(int pacienteId)
        {
            _logger.LogInformation($"Buscando anamneses do paciente com ID: {pacienteId}");
            try
            {
                var anamneses = await _context.Anamneses
                    .Where(a => a.PacienteId == pacienteId)
                    .OrderByDescending(a => a.DataPreenchimento)
                    .ToListAsync();

                return Ok(anamneses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar anamneses do paciente {pacienteId}");
                return StatusCode(500, new { message = "Erro ao buscar anamneses", error = ex.Message });
            }
        }
    }
}
