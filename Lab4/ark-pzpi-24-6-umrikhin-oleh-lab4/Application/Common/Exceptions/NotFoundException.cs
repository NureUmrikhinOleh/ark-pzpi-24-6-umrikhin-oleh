namespace HealthGear.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public static NotFoundException For<TEntity>(object id)
    {
        return new NotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");
    }
}
