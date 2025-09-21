using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonRegistration.API.Data;
using PersonRegistration.API.DTOs;
using PersonRegistration.API.Models;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace PersonRegistration.Tests.Controllers
{
    public class PersonsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly ApplicationDbContext _context;
        private string? _authToken;

        public PersonsControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid());
                    });
                });
            });

            _client = _factory.CreateClient();
            _context = _factory.Services.GetRequiredService<ApplicationDbContext>();
            _context.Database.EnsureCreated();
        }

        [Fact]
        public async Task GetPersons_WithoutAuthentication_ShouldReturnUnauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/persons");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetPersons_WithAuthentication_ShouldReturnOk()
        {
            // Arrange
            await AuthenticateAsync();

            // Act
            var response = await _client.GetAsync("/api/v1/persons");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Fact]
        public async Task CreatePerson_WithValidData_ShouldCreatePerson()
        {
            // Arrange
            await AuthenticateAsync();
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
            var response = await _client.PostAsJsonAsync("/api/v1/persons", personDto);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
            var createdPerson = await response.Content.ReadFromJsonAsync<PersonResponseDto>();
            createdPerson.Should().NotBeNull();
            createdPerson!.Nome.Should().Be("João Silva");
        }

        [Fact]
        public async Task CreatePerson_WithInvalidCpf_ShouldReturnBadRequest()
        {
            // Arrange
            await AuthenticateAsync();
            var personDto = new PersonCreateDto
            {
                Nome = "João Silva",
                CPF = "12345678901", // CPF inválido
                DataNascimento = new DateTime(1990, 1, 1)
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/persons", personDto);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreatePersonV2_WithValidData_ShouldCreatePerson()
        {
            // Arrange
            await AuthenticateAsync();
            var personDto = new PersonV2CreateDto
            {
                Nome = "Maria Silva",
                Sexo = "Feminino",
                Email = "maria@email.com",
                DataNascimento = new DateTime(1990, 1, 1),
                Naturalidade = "Rio de Janeiro",
                Nacionalidade = "Brasileiro",
                CPF = "12345678909",
                Endereco = "Rua das Flores, 123"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v2/persons", personDto);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
            var createdPerson = await response.Content.ReadFromJsonAsync<PersonResponseDto>();
            createdPerson.Should().NotBeNull();
            createdPerson!.Nome.Should().Be("Maria Silva");
            createdPerson.Endereco.Should().Be("Rua das Flores, 123");
        }

        [Fact]
        public async Task CreatePersonV2_WithoutAddress_ShouldReturnBadRequest()
        {
            // Arrange
            await AuthenticateAsync();
            var personDto = new PersonV2CreateDto
            {
                Nome = "Maria Silva",
                CPF = "12345678909",
                DataNascimento = new DateTime(1990, 1, 1),
                Endereco = "" // Endereço vazio
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v2/persons", personDto);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task UpdatePerson_WithValidData_ShouldUpdatePerson()
        {
            // Arrange
            await AuthenticateAsync();
            
            // Create a person first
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
            var response = await _client.PutAsJsonAsync($"/api/v1/persons/{person.Id}", updateDto);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            var updatedPerson = await response.Content.ReadFromJsonAsync<PersonResponseDto>();
            updatedPerson.Should().NotBeNull();
            updatedPerson!.Nome.Should().Be("João Silva Santos");
        }

        [Fact]
        public async Task DeletePerson_WithExistingId_ShouldDeletePerson()
        {
            // Arrange
            await AuthenticateAsync();
            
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
            var response = await _client.DeleteAsync($"/api/v1/persons/{person.Id}");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
        }

        private async Task AuthenticateAsync()
        {
            if (_authToken != null) return;

            var loginDto = new LoginDto
            {
                Username = "admin",
                Password = "admin123"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                _authToken = loginResponse!.Token;
                _client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken);
            }
        }

        public void Dispose()
        {
            _context.Dispose();
            _client.Dispose();
        }
    }
}



