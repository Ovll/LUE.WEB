using LUE.Web.Models; // Assuming ProductType enum is defined here

namespace LUE.Web.Services
{
    public class ProductTypeService : IProductTypeService
    {
        /// <summary>
        /// Retrieves all available product type names by iterating through the ProductType enum.
        /// </summary>
        /// <returns>A list of product type names (e.g., "Sedan", "SUV").</returns>
        public IEnumerable<string> GetAllProductTypeNames()
        {
            // Get all names from the ProductType enum and convert them to a list of strings.
            // This assumes your ProductType enum values directly correspond to the names you want to display.
            return Enum.GetNames(typeof(ProductType)).ToList();
        }
    }
}
