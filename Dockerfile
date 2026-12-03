FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props ./
COPY src/PaymentsWebhook.Domain/PaymentsWebhook.Domain.csproj src/PaymentsWebhook.Domain/
COPY src/PaymentsWebhook.Application/PaymentsWebhook.Application.csproj src/PaymentsWebhook.Application/
COPY src/PaymentsWebhook.Infrastructure/PaymentsWebhook.Infrastructure.csproj src/PaymentsWebhook.Infrastructure/
COPY src/PaymentsWebhook.Api/PaymentsWebhook.Api.csproj src/PaymentsWebhook.Api/
RUN dotnet restore src/PaymentsWebhook.Api/PaymentsWebhook.Api.csproj

COPY src/ src/
RUN dotnet publish src/PaymentsWebhook.Api/PaymentsWebhook.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "PaymentsWebhook.Api.dll"]
