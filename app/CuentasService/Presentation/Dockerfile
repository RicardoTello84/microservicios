# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY microservicios.sln ./
COPY app/ ./app/

RUN dotnet restore app/CuentasService/Presentation/CuentasService.Presentation.csproj --verbosity minimal
RUN dotnet publish app/CuentasService/Presentation/CuentasService.Presentation.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Fuentes para Skia/QuestPDF (sin mscorefonts)
RUN apt-get update && apt-get install -y --no-install-recommends \
    fontconfig \
    fonts-dejavu \
    fonts-liberation \
 && rm -rf /var/lib/apt/lists/*

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "CuentasService.Presentation.dll"]