using LUE.Web.DTOs;
using LUE.Web.Models;

namespace LUE.Web.Services
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(Guid id);
        Task<Client> CreateClientAsync(CreateClientDto createDto);
        Task<Client?> UpdateClientAsync(Guid id, CreateClientDto updateDto);
        Task<bool> DeleteClientAsync(Guid id);
    }
}
