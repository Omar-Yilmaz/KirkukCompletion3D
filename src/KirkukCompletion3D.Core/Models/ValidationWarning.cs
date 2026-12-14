namespace KirkukCompletion3D.Core.Models;

public readonly record struct ValidationWarning(
    string Code,
    ValidationSeverity Severity,
    string ElementName,
    string Message);
