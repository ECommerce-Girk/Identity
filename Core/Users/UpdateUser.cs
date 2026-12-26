using Base;
using Core.Abstractions;
using Core.ValueObjects;

namespace Core.Users;

public class UpdateUserModel
{
    public required Guid Id { get; set; }
    public Optional<string> Name { get; set; }
    public Optional<Email> Email { get; set; }
    public Optional<Password> Password { get; set; }
}

public class UpdateUser(
    IUoW _uow,
    IPasswordHasher _passwordHasher)
{
    public async Task<User> Execute(UpdateUserModel model, CancellationToken ct)
    {
        var user = await _uow.Get<User>(model.Id, ct: ct);

        if(user == null)
            throw new Exception("User not found");

        if (model.Name.TryGetValue(out var name))
            user.Name = name;

        if (model.Email.TryGetValue(out var email))
            user.Email = email;

        if (model.Password.TryGetValue(out var password))
            user.PasswordHash = _passwordHasher.Hash(password);

        await _uow.SaveChanges(ct);
        return user;
    }
}