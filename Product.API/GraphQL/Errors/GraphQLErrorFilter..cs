using HotChocolate.Execution;
using Product.Application.Exceptions;
using Product.Domain.Exceptions;

namespace Product.API.GraphQL.Errors
{
    public class GraphQLErrorFilter: IErrorFilter
    {
        public IError OnError(IError error) {

            if (error.Exception is DomainException domainException) {
                return error
                    .WithMessage(domainException.Message)
                    .WithCode("DOMAIN_ERROR");
            }

            if (error.Exception is NotFoundException notFoundException)
            {
                return error
                    .WithMessage(notFoundException.Message)
                    .WithCode("NOT_FOUND");
            }

            if (error.Exception is ArgumentException argumentException)
            {
                return error
                    .WithMessage(argumentException.Message)
                    .WithCode("VALIDATION_ERROR");
            }

            return error
                .WithMessage("An unexpected error occurred.")
                .WithCode("INTERNAL_ERROR");

        }
    }
}
