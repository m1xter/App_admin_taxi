FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/TaxiAdmin.Domain/TaxiAdmin.Domain.csproj src/TaxiAdmin.Domain/
COPY src/TaxiAdmin.Application/TaxiAdmin.Application.csproj src/TaxiAdmin.Application/
COPY src/TaxiAdmin.Infrastructure/TaxiAdmin.Infrastructure.csproj src/TaxiAdmin.Infrastructure/
COPY src/TaxiAdmin.Api/TaxiAdmin.Api.csproj src/TaxiAdmin.Api/

RUN dotnet restore src/TaxiAdmin.Api/TaxiAdmin.Api.csproj

COPY src/TaxiAdmin.Domain/ src/TaxiAdmin.Domain/
COPY src/TaxiAdmin.Application/ src/TaxiAdmin.Application/
COPY src/TaxiAdmin.Infrastructure/ src/TaxiAdmin.Infrastructure/
COPY src/TaxiAdmin.Api/ src/TaxiAdmin.Api/

RUN dotnet publish src/TaxiAdmin.Api/TaxiAdmin.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update \
  && apt-get install -y --no-install-recommends curl \
  && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TaxiAdmin.Api.dll"]
