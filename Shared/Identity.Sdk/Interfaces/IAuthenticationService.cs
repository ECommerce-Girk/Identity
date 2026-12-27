using Base;
using System.Threading.Tasks;

namespace Identity.Sdk;

public interface IAuthenticationService
{
	Task<UserResponse> Login(UserLoginRequest request);
}