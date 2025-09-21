using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonRegistration.API.DTOs;
using PersonRegistration.API.Services;

namespace PersonRegistration.API.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/persons")]
    [Authorize]
    public class PersonsV2Controller : ControllerBase
    {
        private readonly IPersonV2Service _personV2Service;

        public PersonsV2Controller(IPersonV2Service personV2Service)
        {
            _personV2Service = personV2Service;
        }

        /// <summary>
        /// Lista todas as pessoas cadastradas (versão 2 - com endereço obrigatório)
        /// </summary>
        /// <returns>Lista de pessoas</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonResponseDto>>> GetAllPersons()
        {
            var persons = await _personV2Service.GetAllPersonsAsync();
            return Ok(persons);
        }

        /// <summary>
        /// Busca uma pessoa pelo ID (versão 2 - com endereço obrigatório)
        /// </summary>
        /// <param name="id">ID da pessoa</param>
        /// <returns>Dados da pessoa</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonResponseDto>> GetPerson(int id)
        {
            var person = await _personV2Service.GetPersonByIdAsync(id);
            if (person == null)
            {
                return NotFound(new { message = "Pessoa não encontrada" });
            }

            return Ok(person);
        }

        /// <summary>
        /// Busca uma pessoa pelo CPF (versão 2 - com endereço obrigatório)
        /// </summary>
        /// <param name="cpf">CPF da pessoa</param>
        /// <returns>Dados da pessoa</returns>
        [HttpGet("cpf/{cpf}")]
        public async Task<ActionResult<PersonResponseDto>> GetPersonByCpf(string cpf)
        {
            var person = await _personV2Service.GetPersonByCpfAsync(cpf);
            if (person == null)
            {
                return NotFound(new { message = "Pessoa não encontrada" });
            }

            return Ok(person);
        }

        /// <summary>
        /// Cadastra uma nova pessoa (versão 2 - endereço obrigatório)
        /// </summary>
        /// <param name="personDto">Dados da pessoa</param>
        /// <returns>Dados da pessoa cadastrada</returns>
        [HttpPost]
        public async Task<ActionResult<PersonResponseDto>> CreatePerson([FromBody] PersonV2CreateDto personDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var person = await _personV2Service.CreatePersonAsync(personDto);
                return CreatedAtAction(nameof(GetPerson), new { id = person.Id }, person);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza os dados de uma pessoa (versão 2 - endereço obrigatório)
        /// </summary>
        /// <param name="id">ID da pessoa</param>
        /// <param name="personDto">Novos dados da pessoa</param>
        /// <returns>Dados atualizados da pessoa</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<PersonResponseDto>> UpdatePerson(int id, [FromBody] PersonV2UpdateDto personDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var person = await _personV2Service.UpdatePersonAsync(id, personDto);
                if (person == null)
                {
                    return NotFound(new { message = "Pessoa não encontrada" });
                }

                return Ok(person);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Remove uma pessoa (versão 2)
        /// </summary>
        /// <param name="id">ID da pessoa</param>
        /// <returns>Resultado da operação</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePerson(int id)
        {
            var result = await _personV2Service.DeletePersonAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Pessoa não encontrada" });
            }

            return NoContent();
        }
    }
}



