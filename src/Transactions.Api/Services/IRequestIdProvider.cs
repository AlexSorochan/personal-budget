namespace Transactions.Api.Services;

public interface IRequestIdProvider
{
    Guid Id { get; }
}
