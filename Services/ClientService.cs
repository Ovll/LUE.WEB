using LUE.Web.DTOs;
using LUE.Web.Models;
using LUE.Web.Repositories;

namespace LUE.Web.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync()
        {
            return await _clientRepository.GetAllClientsAsync();
        }

        public async Task<Client?> GetClientByIdAsync(Guid id)
        {
            return await _clientRepository.GetClientByIdAsync(id);
        }

        public async Task<Client> CreateClientAsync(CreateClientDto createDto)
        {
            var client = new Client
            {
                Name = createDto.Name,
                Address = createDto.Address,
                PhoneNumber = createDto.PhoneNumber,
            };

            await _clientRepository.AddClientAsync(client);
            await _clientRepository.SaveChangesAsync();

            return client;
        }

        public async Task<Client?> UpdateClientAsync(Guid id, CreateClientDto updateDto)
        {
            var client = await _clientRepository.GetClientByIdAsync(id);
            if (client == null)
                return null;

            client.Name = updateDto.Name;
            client.Address = updateDto.Address;
            client.PhoneNumber = updateDto.PhoneNumber;

            await _clientRepository.UpdateClientAsync(client);
            await _clientRepository.SaveChangesAsync();

            return client;
        }

        public async Task<bool> DeleteClientAsync(Guid id)
        {
            var clientExists = await _clientRepository.ClientExistsAsync(id);
            if (!clientExists)
                return false;

            await _clientRepository.DeleteClientAsync(id);
            await _clientRepository.SaveChangesAsync();
            return true;
        }
    }
}
