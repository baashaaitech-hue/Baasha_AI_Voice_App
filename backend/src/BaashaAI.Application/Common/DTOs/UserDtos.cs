namespace BaashaAI.Application.Common.DTOs;

public record TenantUserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt,
    DateTime CreatedAt);

public record CreateUserRequest(
    string Email,
    string FirstName,
    string LastName,
    string Role,
    Guid? TenantId);

public record CreateUserResponse(
    TenantUserDto User,
    string TemporaryPassword);
