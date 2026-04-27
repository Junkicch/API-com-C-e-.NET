using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Infra;
using ProductClientHub.Comunication.Response;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.GetById
{
    public class GetClientByIdUseCase
    {
        public ResponseClientJson Execute(Guid id)
        {
            var dbContext = new ProductClientHubDbContext();
            var client = dbContext.Clients.Include(client => client.Products).FirstOrDefault(client => client.Id == id);
            if (client == null)
                throw new NotFoundException("Client not found");
            return new ResponseClientJson
            {
                Id = client.Id,
                Name = client.Name,
                Email = client.Email,
                Products = new List<ResponseAllProductsJson>
                {
                    new ResponseAllProductsJson
                    {
                        Products = client.Products.Select(product => new ResponseShortProductJson
                        {
                            Id = product.Id,
                            Name = product.Name,
                        }).ToList()
                    }
                }
            };
        } 
    }
}
