using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.Interfaces;

public interface IPosProductRepository
{
    // Gets a PosProduct by id.
    Task<PosProduct?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default);

    // Gets a list of PosProducts by their id.
    Task<IReadOnlyList<PosProduct>> GetByIdsAsync(
        IReadOnlyCollection<string> ids,
        CancellationToken cancellationToken = default);
}