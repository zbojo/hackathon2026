FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props Hackathon.slnx ./
COPY src/Hackathon.Domain/Hackathon.Domain.csproj src/Hackathon.Domain/
COPY src/Hackathon.Application/Hackathon.Application.csproj src/Hackathon.Application/
COPY src/Hackathon.Infrastructure/Hackathon.Infrastructure.csproj src/Hackathon.Infrastructure/
COPY src/Hackathon.Api/Hackathon.Api.csproj src/Hackathon.Api/
RUN dotnet restore src/Hackathon.Api/Hackathon.Api.csproj
COPY src/ src/
RUN dotnet publish src/Hackathon.Api/Hackathon.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Hackathon.Api.dll"]
