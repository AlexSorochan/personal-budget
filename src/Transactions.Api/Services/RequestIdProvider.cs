namespace Transactions.Api.Services;

public class RequestIdProvider : IRequestIdProvider, ISingletonId, IScopedId, ITransientId
{
    public Guid Id { get; }

    public RequestIdProvider()
    {
        Id = Guid.NewGuid();
    }
}
