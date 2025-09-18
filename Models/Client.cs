using System.ComponentModel.DataAnnotations;

namespace LUE.Web.Models
{
    public class Client
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid(); // Unique identifier for the client
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        // Navigation property for orders placed by this client
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
