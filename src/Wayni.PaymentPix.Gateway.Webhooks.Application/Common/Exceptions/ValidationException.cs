using FluentValidation.Results;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Exceptions;

/// <summary>
/// Representa una excepción por validación de entidad
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string nombreEntidad) : base($"Se han producido uno o más fallos de validación en '{nombreEntidad}'.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string nombreEntidad, IEnumerable<ValidationFailure> failures) : this(nombreEntidad)
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }

    public IDictionary<string, string[]> Errors { get; }
}
