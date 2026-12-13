namespace Module4.Core.Abstractions;

// Implemented by Api CurrentUser accessor; called by Api controllers and services.
public interface ICurrentUser
{
    int? UserId { get; }
    string? Role { get; }
    bool IsAdmin { get; }
    int RequireUserId();
}
