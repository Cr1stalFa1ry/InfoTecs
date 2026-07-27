namespace Shared;

public record Error
{
    public static Error None = new Error(string.Empty, string.Empty, ErrorType.None, null);
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }
    public string? InvalidField { get; }

    public Error(string code, string message, ErrorType type, string? invalidField = null)
    {
        Code = code;
        Message = message;
        Type = type;
        InvalidField = invalidField;
    }
    
    public static Error NotFound(string? code, string message) => 
        new(code ?? "record.not.found", message, ErrorType.NotFound);
    
    public static Error Conflict(string? code, string message) => 
        new(code ?? "value.is.conflict", message, ErrorType.Conflict);
    
    public static Error Failure(string? code, string message) => 
        new(code ?? "failure", message, ErrorType.Failure);
    
    public static Error Validation(string? code, string message) => 
        new(code ?? "value.is.invalid", message, ErrorType.Validation);
}

public enum ErrorType
{
    None,
    Validation,
    NotFound,
    Failure,
    Conflict
}