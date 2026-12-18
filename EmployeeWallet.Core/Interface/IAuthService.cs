namespace EmployeeWallet.Core.Interface;
using EmployeeWallet.Core.DTOs;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}