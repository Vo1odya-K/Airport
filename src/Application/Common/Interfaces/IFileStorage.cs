namespace Application.Common.Interfaces;

public interface IFileStorage
{
    Task Save(
        string path,
        Stream content,
        CancellationToken cancellationToken);

    Task Delete(
        string path,
        CancellationToken cancellationToken);
}