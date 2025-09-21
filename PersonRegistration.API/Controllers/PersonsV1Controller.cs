using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonRegistration.API.DTOs;
using PersonRegistration.API.Services;
using System.Security.Claims;

namespace PersonRegistration.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/persons")]
    [Authorize]
    public class PersonsV1Controller : ControllerBase
    {
        private readonly IPersonV1Service _personV1Service;

        public PersonsV1Controller(IPersonV1Service personV1Service)
        {
            _personV1Service = personV1Service;
        }

        /// <summary>
        /// Lista todas as pessoas cadastradas
        /// </summary>
        /// <returns>Lista de pessoas</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonResponseDto>>> GetAllPersons()
        {
            var persons = await _personV1Service.GetAllPersonsAsync();
            return Ok(persons);
        }

        /// <summary>
        /// Busca uma pessoa pelo ID
        /// </summary>
        /// <param name="id">ID da pessoa</param>
        /// <returns>Dados da pessoa</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonResponseDto>> GetPerson(int id)
        {
            var person = await _personV1Service.GetPersonByIdAsync(id);
            if (person == null)
            {
                return NotFound(new { message = "Pessoa não encontrada" });
            }

            return Ok(person);
        }

        /// <summary>
        /// Busca uma pessoa pelo CPF
        /// </summary>
        /// <param name="cpf">CPF da pessoa</param>
        /// <returns>Dados da pessoa</returns>
        [HttpGet("cpf/{cpf}")]
        public async Task<ActionResult<PersonResponseDto>> GetPersonByCpf(string cpf)
        {
            var person = await _personV1Service.GetPersonByCpfAsync(cpf);
            if (person == null)
            {
                return NotFound(new { message = "Pessoa não encontrada" });
            }

            return Ok(person);
        }

        /// <summary>
        /// Cadastra uma nova pessoa
        /// </summary>
        /// <param name="personDto">Dados da pessoa</param>
        /// <returns>Dados da pessoa cadastrada</returns>
        [HttpPost]
        public async Task<ActionResult<PersonResponseDto>> CreatePerson([FromBody] PersonCreateDto personDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var person = await _personV1Service.CreatePersonAsync(personDto);
                return CreatedAtAction(nameof(GetPerson), new { id = person.Id }, person);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza os dados de uma pessoa
        /// </summary>
        /// <param name="id">ID da pessoa</param>
        /// <param name="personDto">Novos dados da pessoa</param>
        /// <returns>Dados atualizados da pessoa</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<PersonResponseDto>> UpdatePerson(int id, [FromBody] PersonUpdateDto personDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var person = await _personV1Service.UpdatePersonAsync(id, personDto);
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
        /// Remove uma pessoa
        /// </summary>
        /// <param name="id">ID da pessoa</param>
        /// <returns>Resultado da operação</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePerson(int id)
        {
            var result = await _personV1Service.DeletePersonAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Pessoa não encontrada" });
            }

            return NoContent();
        }
    }
}



