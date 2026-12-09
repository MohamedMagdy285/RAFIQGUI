using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;

namespace RAFIQ.Core.Interfaces;

public interface IAccountService
{
    Task<UserResponse> LoginAsync(LoginDTO request, CancellationToken cancellationToken = default);
    Task<UserResponse> RegisterAsync(RegisterDTO request, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> PhoneNumberExistsAsync(string phoneNumber, CancellationToken cancellationToken = default);
}

