using PJATK_APBD_Cw7_s27026.DTOs;

namespace PJATK_APBD_Cw7_s27026.Services;

public interface IPcService
{
    Task<IEnumerable<PcResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<PcDetailsResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PcResponse> CreateAsync(PcRequest request, CancellationToken cancellationToken);
    Task<PcResponse?> UpdateAsync(int id, PcRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
