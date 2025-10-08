namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Validators;

public static class PaginationValidator
{
    public static IRuleBuilderOptions<T, IPaginationValid> PaginationValid<T>(this IRuleBuilder<T, IPaginationValid> ruleBuilder)
    {
        return ruleBuilder
            .Must(x => x.PageNumber > 0).WithMessage("El número de página debe ser mayor o igual a 1.")
            .Must(x => x.PageSize > 0).WithMessage("El tamaño de página debe ser mayor o igual a 1.")
            .WithName("Paginación inválida");
    }
}