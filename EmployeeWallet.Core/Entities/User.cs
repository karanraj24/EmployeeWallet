using EmployeeWallet.Core.Enums;
namespace EmployeeWallet.Core.Entities;

public class User
{
    public Guid UserId {get; set;} = Guid.NewGuid();

    public string FullName {get; set;} = string.Empty;

    public string Email {get; set;} = string.Empty;

    public string PasswordHash {get; set;} = string.Empty;

    public UserRole Role {get; set;}

    public bool IsActive {get; set;} = true;
 
}