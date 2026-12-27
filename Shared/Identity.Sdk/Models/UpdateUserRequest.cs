using Base;

namespace Identity.Sdk;

public sealed record UpdateUserRequest
{
    public Optional<string> Name { get; set; }
    public Optional<Email> Email { get; set; }
    public Optional<Password> Password { get; set; }
};