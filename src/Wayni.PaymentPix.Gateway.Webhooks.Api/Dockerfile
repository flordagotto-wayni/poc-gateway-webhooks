FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Wayni.PaymentPix.Gateway.Webhooks.Api/Wayni.PaymentPix.Gateway.Webhooks.Api.csproj", "src/Wayni.PaymentPix.Gateway.Webhooks.Api/"]
COPY ["src/Wayni.PaymentPix.Gateway.Webhooks.Application/Wayni.PaymentPix.Gateway.Webhooks.Application.csproj", "src/Wayni.PaymentPix.Gateway.Webhooks.Application/"]
COPY ["src/Wayni.PaymentPix.Gateway.Webhooks.Domain/Wayni.PaymentPix.Gateway.Webhooks.Domain.csproj", "src/Wayni.PaymentPix.Gateway.Webhooks.Domain/"]
COPY ["src/Wayni.PaymentPix.Gateway.Webhooks.Infrastructure/Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.csproj", "src/Wayni.PaymentPix.Gateway.Webhooks.Infrastructure/"]
RUN dotnet restore "src/Wayni.PaymentPix.Gateway.Webhooks.Api/Wayni.PaymentPix.Gateway.Webhooks.Api.csproj"
COPY . .
WORKDIR "/src/src/Wayni.PaymentPix.Gateway.Webhooks.Api"
RUN dotnet build "Wayni.PaymentPix.Gateway.Webhooks.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Wayni.PaymentPix.Gateway.Webhooks.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Wayni.PaymentPix.Gateway.Webhooks.Api.dll"]
