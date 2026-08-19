namespace Product.API.GraphQL.Payloads
{
    public record CreateProductPayload(
        Guid Id,
        string Message);
}