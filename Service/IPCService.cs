using PJATK_APBD_CW4_s30650.DTOs;

namespace PJATK_APBD_CW4_s30650.Service;

public interface IPCService
{
    Task<IEnumerable<PCResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<PCsDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PCResponse> AddAsync(CreatePCRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdatePCRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}