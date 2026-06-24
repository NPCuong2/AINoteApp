FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY AINoteApp/AINoteApp.Domain/AINoteApp.Domain.csproj AINoteApp/AINoteApp.Domain/
COPY AINoteApp/AINoteApp.Application/AINoteApp.Application.csproj AINoteApp/AINoteApp.Application/
COPY AINoteApp/AINoteApp.Infrastructure/AINoteApp.Infrastructure.csproj AINoteApp/AINoteApp.Infrastructure/
COPY AINoteApp/AINoteApp.API/AINoteApp.API.csproj AINoteApp/AINoteApp.API/
RUN dotnet restore AINoteApp/AINoteApp.API/AINoteApp.API.csproj

COPY . .
RUN dotnet publish AINoteApp/AINoteApp.API/AINoteApp.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AINoteApp.API.dll"]