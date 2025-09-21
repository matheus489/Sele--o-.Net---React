using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PersonRegistration.API.Data;
using PersonRegistration.API.DTOs;
using PersonRegistration.API.Models;
using PersonRegistration.API.Services;
using Xunit;

namespace PersonRegistration.Tests.Services
{
    public class PersonServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly IPersonService _personService;
        private readonly ICpfValidationService _cpfValidationService;

        public PersonServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _cpfValidationService = new CpfValidationService();
            _personService = new PersonService(_context, _cpfValidationService);
        }

        [Fact]
        public async Task CreatePersonAsync_WithValidData_ShouldCreatePerson()
        {
            // Arrange
            var personDto = new PersonCreateDto
            {
                Nome = "João Silva",
                Sexo = "Masculino",
                Email = "joao@email.com",
                DataNascimento = new DateTime(1990, 1, 1),
                Naturalidade = "São Paulo",
                Nacionalidade = "Brasileiro",
                CPF = "11144477735"
            };

            // Act
            var result = await _personService.CreatePersonAsync(personDto);

            // Assert
            result.Should().NotBeNull();
            result.Nome.Should().Be(personDto.Nome);
            result.CPF.Should().Be("11144477735");
            result.DataCadastro.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        }

        [Fact]
        public async Task CreatePersonAsync_WithInvalidCpf_ShouldThrowArgumentException()
        {
            // Arrange
            var personDto = new PersonCreateDto
            {
                Nome = "João Silva",
                CPF = "12345678901", // CPF inválido
                DataNascimento = new DateTime(1990, 1, 1)
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _personService.CreatePersonAsync(personDto));
        }

        [Fact]
        public async Task CreatePersonAsync_WithDuplicateCpf_ShouldThrowArgumentException()
        {
            // Arrange
            var person1 = new Person
            {
                Nome = "João Silva",
                CPF = "11144477735",
                DataNascimento = new DateTime(1990, 1, 1),
                DataCadastro = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };
            _context.Persons.Add(person1);
            await _context.SaveChangesAsync();

            var personDto = new PersonCreateDto
            {
                Nome = "Maria Silva",
                CPF = "11144477735", // CPF duplicado
                DataNascimento = new DateTime(1990, 1, 1)
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _personService.CreatePersonAsync(personDto));
        }

        [Fact]
        public async Task GetPersonByIdAsync_WithExistingId_ShouldReturnPerson()
        {
            // Arrange
            var person = new Person
            {
                Nome = "João Silva",
                CPF = "11144477735",
                DataNascimento = new DateTime(1990, 1, 1),
                DataCadastro = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personService.GetPersonByIdAsync(person.Id);

            // Assert
            result.Should().NotBeNull();
            result!.Nome.Should().Be("João Silva");
        }

        [Fact]
        public async Task GetPersonByIdAsync_WithNonExistingId_ShouldReturnNull()
        {
            // Act
            var result = await _personService.GetPersonByIdAsync(999);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePersonAsync_WithValidData_ShouldUpdatePerson()
        {
            // Arrange
            var person = new Person
            {
                Nome = "João Silva",
                CPF = "11144477735",
                DataNascimento = new DateTime(1990, 1, 1),
                DataCadastro = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            var updateDto = new PersonUpdateDto
            {
                Nome = "João Silva Santos",
                CPF = "11144477735",
                DataNascimento = new DateTime(1990, 1, 1)
            };

            // Act
            var result = await _personService.UpdatePersonAsync(person.Id, updateDto);

            // Assert
            result.Should().NotBeNull();
            result!.Nome.Should().Be("João Silva Santos");
            result.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        }

        [Fact]
        public async Task DeletePersonAsync_WithExistingId_ShouldDeletePerson()
        {
            // Arrange
            var person = new Person
            {
                Nome = "João Silva",
                CPF = "11144477735",
                DataNascimento = new DateTime(1990, 1, 1),
                DataCadastro = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personService.DeletePersonAsync(person.Id);

            // Assert
            result.Should().BeTrue();
            var deletedPerson = await _context.Persons.FindAsync(person.Id);
            deletedPerson.Should().BeNull();
        }

        [Fact]
        public async Task DeletePersonAsync_WithNonExistingId_ShouldReturnFalse()
        {
            // Act
            var result = await _personService.DeletePersonAsync(999);

            // Assert
            result.Should().BeFalse();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}



