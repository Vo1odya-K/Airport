using LanguageExt;

namespace Application.Common.Interfaces;

public interface ITransactionService
{
    Task<Either<TError, TResult>> Execute<TError, TResult>(
        Func<Task<Either<TError, TResult>>> operation,
        CancellationToken cancellationToken);
}