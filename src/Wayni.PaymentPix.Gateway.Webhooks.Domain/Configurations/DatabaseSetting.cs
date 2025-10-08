using System.ComponentModel.DataAnnotations;

namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Configurations;

public class DatabaseSetting : IValidatableObject
{
    /// <summary>
    /// Database key constraint
    /// </summary>
    private const string Key = nameof(DatabaseSetting);

    /// <summary>
    /// The connection string being used to connect for reading purpose
    /// </summary>
    public string ReadConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// The connection string being used to connect for writing purpose
    /// </summary>
    public string WriteConnectionString { get; set; } = string.Empty;
    
    /// <summary>
    /// The connection string being used to connect for dapper
    /// </summary>
    public string DapperConnectionString { get; set; } = string.Empty;
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrEmpty(ReadConnectionString))
            yield return new ValidationResult($"{Key}.{nameof(ReadConnectionString)} is not configured", [nameof(ReadConnectionString)]);

        if (string.IsNullOrEmpty(WriteConnectionString))
            yield return new ValidationResult($"{Key}.{nameof(WriteConnectionString)} is not configured", [nameof(WriteConnectionString)]);
        
        if (string.IsNullOrEmpty(DapperConnectionString))
            yield return new ValidationResult($"{Key}.{nameof(DapperConnectionString)} is not configured", [nameof(DapperConnectionString)]);
    }
}