using FluentValidation;
using ProductClientHub.Comunication.Request;

namespace ProductClientHub.API.UseCases.Clients.SharedValidator
{
    public class RequestClientValidator : AbstractValidator<RequestClientJson>
    {
        public RequestClientValidator() {
            RuleFor(client => client.Name)
                .NotEmpty().WithMessage("O nome do cliente é obrigatório.");
            RuleFor(client => client.Email)
                .EmailAddress().WithMessage("O email é obrigatório.");
        }
    }
}
