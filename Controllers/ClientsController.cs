using LUE.Web.DTOs;
using LUE.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LUE.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        /// <summary>
        /// Gets all clients.
        /// </summary>
        /// <returns>A list of clients.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(
                clients.Select(c => new ClientDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Address = c.Address,
                    PhoneNumber = c.PhoneNumber,
                })
            );
        }

        /// <summary>
        /// Gets a client by ID.
        /// </summary>
        /// <param name="id">The client's ID.</param>
        /// <returns>The client details.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClientDto>> GetClient(Guid id)
        {
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null)
            {
                return NotFound($"Client with ID '{id}' not found.");
            }
            return Ok(
                new ClientDto
                {
                    Id = client.Id,
                    Name = client.Name,
                    Address = client.Address,
                    PhoneNumber = client.PhoneNumber,
                }
            );
        }

        /// <summary>
        /// Creates a new client.
        /// </summary>
        /// <param name="createClientDto">Client creation data.</param>
        /// <returns>The created client.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClientDto>> CreateClient(
            [FromBody] CreateClientDto createClientDto
        )
        {
            try
            {
                var createdClient = await _clientService.CreateClientAsync(createClientDto);
                return CreatedAtAction(
                    nameof(GetClient),
                    new { id = createdClient.Id },
                    new ClientDto
                    {
                        Id = createdClient.Id,
                        Name = createdClient.Name,
                        Address = createdClient.Address,
                        PhoneNumber = createdClient.PhoneNumber,
                    }
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // Validation error
            }
        }

        /// <summary>
        /// Updates an existing client's details.
        /// </summary>
        /// <param name="id">The client's ID.</param>
        /// <param name="updateClientDto">Updated client data.</param>
        /// <returns>The updated client.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClientDto>> UpdateClient(
            Guid id,
            [FromBody] CreateClientDto updateClientDto
        )
        {
            try
            {
                var updatedClient = await _clientService.UpdateClientAsync(id, updateClientDto);
                if (updatedClient == null)
                {
                    return NotFound($"Client with ID '{id}' not found.");
                }
                return Ok(
                    new ClientDto
                    {
                        Id = updatedClient.Id,
                        Name = updatedClient.Name,
                        Address = updatedClient.Address,
                        PhoneNumber = updatedClient.PhoneNumber,
                    }
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // Validation error
            }
        }

        /// <summary>
        /// Deletes a client by ID.
        /// </summary>
        /// <param name="id">The client's ID.</param>
        /// <returns>No content if successful.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteClient(Guid id)
        {
            var deleted = await _clientService.DeleteClientAsync(id);
            if (!deleted)
            {
                return NotFound($"Client with ID '{id}' not found.");
            }
            return NoContent();
        }
    }
}
