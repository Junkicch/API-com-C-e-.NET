using ProductClientHub.API.Infra;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Delete
{
    public class DeleteProductUseCase
    {
        public void Execute(Guid Id)
        {
            var dbContext = new ProductClientHubDbContext();
            var product = dbContext.Products.FirstOrDefault(product => product.Id == Id);
            if (product == null)
            {
                throw new NotFoundException("Produto não encontrado.");
            }
            dbContext.Products.Remove(product);
            dbContext.SaveChanges();
        }
    }
}
