using System.ComponentModel.DataAnnotations;

namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Configurations;

public class AppConfigurationSetting : IValidatableObject
{
    public const string Key = nameof(AppConfigurationSetting);
    
    public string Version { get; set; } = null!;
    public string App { get; set; } = null!;
    public string? AppFlavor { get; set; }
    public string? AppFlavorSubscript { get; set; }
    public string? ApplicationUrl { get; set; }
    public string? AppName { get; set; }
    public string? Company { get; set; }
    public string? Copyright { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrEmpty(Version))
            yield return new ValidationResult($"{nameof(Key)}.{nameof(Version)} is not configured", [nameof(Version)]);
        
        if (string.IsNullOrEmpty(App))
            yield return new ValidationResult($"{nameof(Key)}.{nameof(App)} is not configured", [nameof(App)]);
    }
}