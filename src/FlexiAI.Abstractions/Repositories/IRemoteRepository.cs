namespace FlexiAI.Abstractions.Repositories;

public interface IRemoteRepository<T>
{
    Task<bool> TestConnectionAsync();
}
