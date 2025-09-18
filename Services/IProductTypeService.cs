namespace LUE.Web.Services
{
    public interface IProductTypeService
    {
        /// <summary>
        /// Retrieves all available product type names as a list of strings.
        /// </summary>
        /// <returns>A list of product type names (e.g., "Sedan", "SUV").</returns>
        IEnumerable<string> GetAllProductTypeNames();
    }
}
