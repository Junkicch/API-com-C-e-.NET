using ProductClientHub.API.Entities;
using ProductClientHub.API.Infra;
using ProductClientHub.API.UseCases.Products.SharedValidator;
using ProductClientHub.Comunication.Request;
using ProductClientHub.Comunication.Response;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Register
{
    public class RegisterProductUseCase
    {
        public ResponseShortProductJson Execute(Guid clientId, RequestProductJson request)
        {
            var dbContext = new ProductClientHubDbContext();
            Validate(dbContext, clientId, request);
            var entity = new Product
            {
                Name = request.Name,
                Brand = request.Brand,
                Price = request.Price,
                ClientId = clientId
            };
            dbContext.Products.Add(entity);
            dbContext.SaveChanges();
            return new ResponseShortProductJson
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        private void Validate(ProductClientHubDbContext dbContext, Guid clientId, RequestProductJson request)
        {
            var clientExist = dbContext.Clients.Any(client => client.Id == clientId);
            if (clientExist == false)
                throw new NotFoundException("Client not found");
            var validate = new RequestProductValidator();
            var result = validate.Validate(request);
            if (!result.IsValid)
            {
                throw new ArgumentException("Invalid product request");
            }
        }
    }
}
