using Base;

namespace Identity.Sdk;

public record UserLoginRequest(string Email, string Password);