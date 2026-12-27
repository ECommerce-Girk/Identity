using Base;
using Refit;
using System.Threading.Tasks;
using Identity.Sdk;

namespace Identity.Refit;

public interface IUserApi
{
	[Post("api/v1/users")]
	Task<UserResponse> CreateUser([Body] CreateUserRequest request);

	[Put("api/v1/users/{id}")]
	Task<UserResponse> UpdateUser([AliasAs("id")] Guid id, [Body] UpdateUserRequest request);
}