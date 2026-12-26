using Core.ValueObjects;

namespace Api.Models.Responses;

public record UserResponse(Guid Id, Email Email);