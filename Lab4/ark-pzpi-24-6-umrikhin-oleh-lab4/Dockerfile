# Образ серверної частини HealthGear (ASP.NET Core).
# Збирається з кореня рішення: docker build -t healthgear-api .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Спершу лише файли проєктів, щоб відновлені пакети кешувалися між збірками.
COPY Domain/HealthGear.Domain.csproj Domain/
COPY Application/HealthGear.Application.csproj Application/
COPY Infrastructure/HealthGear.Infrastructure.csproj Infrastructure/
COPY HealthGear/HealthGear.csproj HealthGear/
RUN dotnet restore HealthGear/HealthGear.csproj

COPY Domain/ Domain/
COPY Application/ Application/
COPY Infrastructure/ Infrastructure/
COPY HealthGear/ HealthGear/
RUN dotnet publish HealthGear/HealthGear.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Застосунок працює без прав root.
USER $APP_UID
ENTRYPOINT ["dotnet", "HealthGear.dll"]
