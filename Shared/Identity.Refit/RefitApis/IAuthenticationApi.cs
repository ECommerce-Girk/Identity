using Base;
using Refit;
using System.Threading.Tasks;
using Identity.Sdk;

namespace Identity.Refit;

public interface IAuthenticationApi
{
	[Post("api/login")]
	Task<UserResponse> Login([Body] UserLoginRequest request);
}