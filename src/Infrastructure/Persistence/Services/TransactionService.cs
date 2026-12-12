using Application.Common.Interfaces;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Services;

public class TransactionService(
    ApplicationDbContext context) : ITransactionService
{
    public async Task<Either<TError, TResult>> Execute<TError, TResult>(
        Func<Task<Either<TError, TResult>>> operation,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            var result = await operation();

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);

                context.ChangeTracker.Clear();
            }

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            context.ChangeTracker.Clear();

            throw;
        }
    }
}