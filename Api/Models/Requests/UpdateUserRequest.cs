using Base;
using Core.ValueObjects;

namespace Api.Models.Requests;

public sealed record UpdateUserRequest
{
    public Optional<string> Name { get; set; }
    public Optional<Email> Email { get; set; }
    public Optional<Password> Password { get; set; }  
};
