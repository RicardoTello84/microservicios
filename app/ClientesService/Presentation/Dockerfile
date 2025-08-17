# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY microservicios.sln ./
COPY app/ ./app/

RUN dotnet restore app/ClientesService/Presentation/ClientesService.Presentation.csproj
RUN dotnet publish app/ClientesService/Presentation/ClientesService.Presentation.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "ClientesService.Presentation.dll"]