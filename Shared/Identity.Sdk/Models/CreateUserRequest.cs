using Base;

namespace Identity.Sdk;

public record CreateUserRequest(string Name, Email Email, Password Password);