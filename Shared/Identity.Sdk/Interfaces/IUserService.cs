using Base;
using System.Threading.Tasks;

namespace Identity.Sdk;

public interface IUserService
{
	Task<UserResponse> CreateUser(CreateUserRequest request);

	Task<UserResponse> UpdateUser(Guid id, UpdateUserRequest request);
}