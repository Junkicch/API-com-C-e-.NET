using ProductClientHub.API.Infra;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.Delete
{
    public class DeleteClientUseCase
    {
        public void Execute(Guid Id)
        {
            var dbContext = new ProductClientHubDbContext();
            var client = dbContext.Clients.FirstOrDefault(client => client.Id == Id);
            if (client == null)
            {
                throw new NotFoundException("Cliente não encontrado.");
            }
            dbContext.Clients.Remove(client);
            dbContext.SaveChanges();
        }
    }
}
