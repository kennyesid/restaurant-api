
namespace Rest.Domain.Repositories.Product
{
    public interface IProductRepository
    {
        Task<IEnumerable<Rest.Domain.Entities.Product>> GetAllProducts();
    }
}
