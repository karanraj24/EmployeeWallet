namespace EmployeeWallet.Core.DTOs;

public class LoginResponse
{
    public string AccessToken {get; set;} = string.Empty;

    public DateTime ExpireAt {get; set;}
    public string Email {get; set; } = string.Empty;

    public string Role {get; set; } = string.Empty;
}