using RIRules.Models;

namespace RIRules.Services
{
    public interface IRegulationsService
    {
        Task<List<RegulationResultVm>> SearchAsync(RegulationSearchInput input, CancellationToken ct = default);
    }
}
