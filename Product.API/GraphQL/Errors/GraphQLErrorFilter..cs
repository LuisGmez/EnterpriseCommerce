using HotChocolate;
using HotChocolate.Execution;
using Product.Domain.Exceptions;

namespace Product.API.GraphQL.Errors
{
    public class GraphQLErrorFilter: IErrorFilter
    {
        public IError OnError(IError error) {

            if (error.Exception is DomainException domainException) {
                return error
                    .WithMesREMOVED_USERge(domainException.MesREMOVED_USERge)
                    .WithCode("DOMAIN_ERROR");
            }

            if (error.Exception is ArgumentException argumentException)
            {
                return error
                    .WithMesREMOVED_USERge(argumentException.MesREMOVED_USERge)
                    .WithCode("VALIDATION_ERROR");
            }

            return error
                .WithMesREMOVED_USERge("An unexpected error occurred.")
                .WithCode("INTERNAL_ERROR");

        }
    }
}
