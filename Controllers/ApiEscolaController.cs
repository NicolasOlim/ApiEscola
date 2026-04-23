using ApiEscola.Models;
using ApiEscola.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiEscola.Controllers
{
     [ApiController]
        [Route("api/[controller]")]

        public class EscolaController : ControllerBase
        {
            private readonly EscolaService _service;

            public EscolaController(EscolaService service)
            {
                _service = service;
            }

        ///<summary>
        /// Obtém todos os Alunos.
        /// </summary>
        /// <remarks>
        /// Esse metodo tem como objetivo retornar todos os alunos que estão registrados no banco.
        /// 
        /// </remarks>
        /// <response code="200">Retorna a lista de registros com sucesso.</response>
        /// <response code="500">Erro interno do servidor ao tentar buscar os registros.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> Get()
            {
                var alunos = await _service.GetAll();
                return Ok(alunos);
            }


        /// <summary>
        /// Metodo para obter um Aluno especifico pelo seu id.
        /// </summary>
        ///<remarks>
        /// Esse metodo tem como foco buscar um aluno especifico baseado no id inserido pelo usuario manualmente, então insira um numero inteiro e positivo para que o sistema possa buscar sem problemas
        ///
        ///
        /// </remarks>
        /// <param name="id">O identificador único (ID) do Aluno.</param>
        /// <response code="200">Retorna o registro correspondente ao ID informado.</response>
        /// <response code="404">Caso não exista nenhum registro com o ID informado.</response>
        /// <response code="500">Erro interno do servidor.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
            {
         

            try
            {
                var aluno = await _service.GetById(id);

                if (aluno == null)
                {
                    
                    return NotFound(new { message = $"Aluno com ID {id} não foi encontrado no sistema." });
                }

                return Ok(aluno);
            }
            catch (Exception ex)
            {
                
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = $"Ocorreu um erro interno ao tentar buscar o aluno com ID {id}.",
                    detalhe = ex.Message
                });
            }
        }

        /// <summary>
        /// Metodo para criar um novo Aluno. 
        /// </summary>
        ///<remarks>
        ///
        /// O id e gerado automaticamente então deixe o campo zerado ou apage como o exemplo abaixo.
        /// 
        /// Exemplo:
        ///
        ///    
        ///     {
        ///    
        ///     "aluno": "Jacinto",
        ///     "materia": "Historia",
        ///     "nota": 9,
        ///     "professor": "Lucas",
        ///     "turno": "noite",
        ///     "turma": "1º Ano A"
        ///
        ///      }
        /// </remarks>
        /// <param name="aluno">Objeto contendo os dados do Aluno a ser cadastrado.</param>
        /// <response code="201">Registro criado com sucesso. Retorna o novo objeto inserido.</response>
        /// <response code="400">Caso os dados enviados na requisição sejam inválidos.</response>
        /// <response code="500">Erro interno do servidor.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Post([FromBody] Escola aluno)
            {

            if (aluno == null)
            {
                return BadRequest(new { message = "Os dados do aluno não podem ser nulos." });
            }

            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _service.Add(aluno);

                return CreatedAtAction(nameof(GetById), new { id = aluno.Id }, aluno);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Ocorreu um erro interno ao tentar cadastrar o aluno.",
                    detalhe = ex.Message
                });
            }
        }


        /// <summary>
        /// Metodo para atualizar um Aluno existente pelo seu id.
        /// </summary>
        /// <remarks>
        /// **Atenção:** Certifique-se de preencher todos os campos necessários para a atualização.
        /// 
        /// Exemplo:
        ///
        ///     
        ///     {
        ///        "id": 5,
        ///        "aluno": "João da Silva Atualizado",
        ///        "materia": "Matematica",
        ///        "nota": 6,
        ///        "professor": "Fred",
        ///        "turno": "manhã",
        ///        "turma": "2º Ano A"
        ///        
        ///
        ///     }
        ///
        /// </remarks>
        /// <param name="id">O identificador único (ID) do Aluno que será atualizado.</param>
        /// <param name="aluno">Objeto contendo os novos dados do Aluno.</param>
        /// <response code="200">Registro atualizado com sucesso.</response>
        /// <response code="400">Caso os dados enviados sejam inválidos ou o ID da URL seja diferente do corpo.</response>
        /// <response code="404">Caso o ID informado não exista no banco de dados.</response>
        /// <response code="500">Erro interno do servidor.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put(int id, [FromBody] Escola aluno)
            {
                var existingAluno = await _service.GetById(id);
                if (existingAluno == null )
                    return NotFound($"Aluno com ID {id} não encontrado.");

                try
                {
                    await _service.Update(aluno);
                    return Ok(aluno);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound($"Aluno com ID {id} não encontrado.");
                }
            }
        /// <summary>
        /// Metodo para deletar um Aluno existente pelo seu id.
        /// </summary>
        /// <remarks>
        /// **Atenção:** Esta metodo  removerá os dados permanentemente, sem chances de recuperação.
        /// 
        /// 
        /// </remarks>
        /// <param name="id">O identificador único (ID) do Aluno que será removido.</param>
        /// <response code="204">Registro deletado com sucesso (Sem conteúdo).</response>
        /// <response code="404">Caso o ID informado não exista no banco de dados.</response>
        /// <response code="500">Erro interno do servidor ao tentar excluir.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
            {
                var existingAluno = await _service.GetById(id);
                if (existingAluno == null)
                    return NotFound($"Aluno com ID {id} não encontrado.");

                await _service.Delete(id);
                return NoContent();



            }
        }
    }

