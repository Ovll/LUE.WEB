using LUE.Web.Data;
using LUE.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LUE.Web.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _context;

        public ClientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync()
        {
            return await _context.Clients.ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(Guid id)
        {
            return await _context.Clients.FindAsync(id);
        }

        public async Task AddClientAsync(Client client)
        {
            await _context.Clients.AddAsync(client);
        }

        public Task UpdateClientAsync(Client client)
        {
            _context.Clients.Update(client);
            return Task.CompletedTask;
        }

        public async Task DeleteClientAsync(Guid id)
        {
            var client = await GetClientByIdAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
            }
        }

        public async Task<bool> ClientExistsAsync(Guid id)
        {
            return await _context.Clients.AnyAsync(c => c.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
