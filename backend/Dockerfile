# Etapa de compilación: usa el SDK completo de .NET 10.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Se copian primero solo los .csproj para aprovechar la caché de capas de Docker en el restore.

COPY src/Core.Domain/Core.Domain.csproj src/Core.Domain/
COPY src/Core.Application/Core.Application.csproj src/Core.Application/
COPY src/Infrastructure/Infrastructure.csproj src/Infrastructure/
COPY src/Presentation.API/Presentation.API.csproj src/Presentation.API/

RUN dotnet restore src/Presentation.API/Presentation.API.csproj

# Después del restore se copia el código fuente completo.
COPY src/Core.Domain/ src/Core.Domain/
COPY src/Core.Application/ src/Core.Application/
COPY src/Infrastructure/ src/Infrastructure/
COPY src/Presentation.API/ src/Presentation.API/

# Publica la API en modo Release.
RUN dotnet publish src/Presentation.API/Presentation.API.csproj -c Release -o /app/publish --no-restore

# Etapa final: imagen de ejecución, más liviana que el SDK.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl se instala para el healthcheck definido en docker-compose.
RUN apt-get update \
  && apt-get install -y --no-install-recommends curl \
  && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Presentation.API.dll"]
