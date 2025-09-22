namespace MiddlewareExample.Services;

public class GuidService : IScopedService, ITransientService
{
    private readonly Guid _id = Guid.NewGuid();
    public Guid Id => _id;
}