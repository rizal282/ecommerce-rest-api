namespace ModularCommerceApi.modules.security.models;

public record RegisterRequest(string Username, string Email, string Password);

public record LoginRequest(string Username, string Password);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record AuthResponse(string Token, string Username, string Email);

public record SecuritySummary(string Name, string Description, string[] Features);