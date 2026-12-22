namespace ECommerce.Application.Common;

public enum ErrorType { None, Failure, Validation, NotFound, Conflict, Forbidden, UnAuthorized }

public sealed record Error(string Code, string Description, ErrorType ErrorType = ErrorType.None)
{
    public static Error None { get; } = new(string.Empty, string.Empty);
    public static Error NotFound(string code = "General.NotFound", string description = "The requested resource was not found.") => new(code, description, ErrorType.NotFound);
    public static Error Failure(string code = "General.Failure", string description = "An unexpected error occurred.") => new(code, description, ErrorType.Failure);
    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);
    public static Error Conflict(string code = "General.Conflict", string description = "The request conflicts with the current state.") => new(code, description, ErrorType.Conflict);
    public static Error Forbidden(string code = "General.Forbidden", string description = "The request is forbidden.") => new(code, description, ErrorType.Forbidden);
    public static Error UnAuthorized(string code = "General.UnAuthorized", string description = "Authentication is required.") => new(code, description, ErrorType.UnAuthorized);
}
