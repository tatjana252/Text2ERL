namespace Text2ERL.Logic.ModelValidator
{
    public enum ValidationSeverity
    {
        Info,
        Warning,
        Error
    }
    public class ValidationResult
    {
        public ValidationResult(string? message = "", ValidationSeverity severity = ValidationSeverity.Info)
        {
            Message = message;
            Severity = severity;
        }

        public bool IsValid => Severity != ValidationSeverity.Error;
        public string? Message { get; set; }
        public ValidationSeverity Severity { get; set; }

        public static ValidationResult[] Success(string message = "") => [];
        public static ValidationResult Fail(string msg ="") => new(msg, ValidationSeverity.Error);
        public static ValidationResult Warning(string msg ="") => new(msg, ValidationSeverity.Warning);
    }
}
