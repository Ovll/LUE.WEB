using LUE.Web.Models;

namespace LUE.Web.Repositories
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(Guid id);
        Task AddClientAsync(Client client);
        Task UpdateClientAsync(Client client);
        Task DeleteClientAsync(Guid id);
        Task<bool> ClientExistsAsync(Guid id);
        Task SaveChangesAsync();
    }
}
