using Microsoft.EntityFrameworkCore;
using PersonRegistration.API.Data;
using PersonRegistration.API.DTOs;
using PersonRegistration.API.Models;

namespace PersonRegistration.API.Services
{
    public interface IPersonV2Service
    {
        Task<IEnumerable<PersonResponseDto>> GetAllPersonsAsync();
        Task<PersonResponseDto?> GetPersonByIdAsync(int id);
        Task<PersonResponseDto?> GetPersonByCpfAsync(string cpf);
        Task<PersonResponseDto> CreatePersonAsync(PersonV2CreateDto personDto);
        Task<PersonResponseDto?> UpdatePersonAsync(int id, PersonV2UpdateDto personDto);
        Task<bool> DeletePersonAsync(int id);
        Task<bool> PersonExistsAsync(int id);
        Task<bool> CpfExistsAsync(string cpf, int? excludeId = null);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }

    public class PersonV2Service : IPersonV2Service
    {
        private readonly ApplicationDbContext _context;
        private readonly ICpfValidationService _cpfValidationService;

        public PersonV2Service(ApplicationDbContext context, ICpfValidationService cpfValidationService)
        {
            _context = context;
            _cpfValidationService = cpfValidationService;
        }

        public async Task<IEnumerable<PersonResponseDto>> GetAllPersonsAsync()
        {
            var persons = await _context.PersonsV2.ToListAsync();
            return persons.Select(MapToResponseDto);
        }

        public async Task<PersonResponseDto?> GetPersonByIdAsync(int id)
        {
            var person = await _context.PersonsV2.FindAsync(id);
            return person != null ? MapToResponseDto(person) : null;
        }

        public async Task<PersonResponseDto?> GetPersonByCpfAsync(string cpf)
        {
            var cleanCpf = _cpfValidationService.CleanCpf(cpf);
            var person = await _context.PersonsV2.FirstOrDefaultAsync(p => p.CPF == cleanCpf);
            return person != null ? MapToResponseDto(person) : null;
        }

        public async Task<PersonResponseDto> CreatePersonAsync(PersonV2CreateDto personDto)
        {
            // Validar CPF
            if (!_cpfValidationService.IsValidCpf(personDto.CPF))
            {
                throw new ArgumentException("CPF inválido");
            }

            var cleanCpf = _cpfValidationService.CleanCpf(personDto.CPF);

            // Verificar se CPF já existe
            if (await CpfExistsAsync(cleanCpf))
            {
                throw new ArgumentException("CPF já está cadastrado");
            }

            // Verificar se Email já existe (se preenchido)
            if (!string.IsNullOrEmpty(personDto.Email) && await EmailExistsAsync(personDto.Email))
            {
                throw new ArgumentException("E-mail já está cadastrado");
            }

            var person = new PersonV2
            {
                Nome = personDto.Nome,
                Sexo = personDto.Sexo,
                Email = personDto.Email,
                DataNascimento = personDto.DataNascimento,
                Naturalidade = personDto.Naturalidade,
                Nacionalidade = personDto.Nacionalidade,
                CPF = cleanCpf,
                Endereco = personDto.Endereco,
                DataCadastro = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.PersonsV2.Add(person);
            await _context.SaveChangesAsync();

            return MapToResponseDto(person);
        }

        public async Task<PersonResponseDto?> UpdatePersonAsync(int id, PersonV2UpdateDto personDto)
        {
            var person = await _context.PersonsV2.FindAsync(id);
            if (person == null)
            {
                return null;
            }

            // Validar CPF
            if (!_cpfValidationService.IsValidCpf(personDto.CPF))
            {
                throw new ArgumentException("CPF inválido");
            }

            var cleanCpf = _cpfValidationService.CleanCpf(personDto.CPF);

            // Verificar se CPF já existe em outro registro
            if (await CpfExistsAsync(cleanCpf, id))
            {
                throw new ArgumentException("CPF já está cadastrado para outra pessoa");
            }

            // Verificar se Email já existe em outro registro (se preenchido)
            if (!string.IsNullOrEmpty(personDto.Email) && await EmailExistsAsync(personDto.Email, id))
            {
                throw new ArgumentException("E-mail já está cadastrado para outra pessoa");
            }

            person.Nome = personDto.Nome;
            person.Sexo = personDto.Sexo;
            person.Email = personDto.Email;
            person.DataNascimento = personDto.DataNascimento;
            person.Naturalidade = personDto.Naturalidade;
            person.Nacionalidade = personDto.Nacionalidade;
            person.CPF = cleanCpf;
            person.Endereco = personDto.Endereco;
            person.DataAtualizacao = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToResponseDto(person);
        }

        public async Task<bool> DeletePersonAsync(int id)
        {
            var person = await _context.PersonsV2.FindAsync(id);
            if (person == null)
            {
                return false;
            }

            _context.PersonsV2.Remove(person);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PersonExistsAsync(int id)
        {
            return await _context.PersonsV2.AnyAsync(p => p.Id == id);
        }

        public async Task<bool> CpfExistsAsync(string cpf, int? excludeId = null)
        {
            var cleanCpf = _cpfValidationService.CleanCpf(cpf);
            var query = _context.PersonsV2.Where(p => p.CPF == cleanCpf);
            
            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            var query = _context.PersonsV2.Where(p => p.Email == email);
            
            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        private static PersonResponseDto MapToResponseDto(PersonV2 person)
        {
            return new PersonResponseDto
            {
                Id = person.Id,
                Nome = person.Nome,
                Sexo = person.Sexo,
                Email = person.Email,
                DataNascimento = person.DataNascimento,
                Naturalidade = person.Naturalidade,
                Nacionalidade = person.Nacionalidade,
                CPF = person.CPF,
                DataCadastro = person.DataCadastro,
                DataAtualizacao = person.DataAtualizacao,
                Endereco = person.Endereco // V2 tem endereço
            };
        }
    }
}
