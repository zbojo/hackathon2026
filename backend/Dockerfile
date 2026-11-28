# Build context is the repository root, so the image can include data/.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend/Directory.Build.props backend/Hackathon.slnx ./
COPY backend/src/Hackathon.Domain/Hackathon.Domain.csproj src/Hackathon.Domain/
COPY backend/src/Hackathon.Application/Hackathon.Application.csproj src/Hackathon.Application/
COPY backend/src/Hackathon.Infrastructure/Hackathon.Infrastructure.csproj src/Hackathon.Infrastructure/
COPY backend/src/Hackathon.Api/Hackathon.Api.csproj src/Hackathon.Api/
RUN dotnet restore src/Hackathon.Api/Hackathon.Api.csproj
COPY backend/src/ src/
RUN dotnet publish src/Hackathon.Api/Hackathon.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
COPY data/seed data/seed
COPY data/curated data/curated
COPY data/demo-cases data/demo-cases
ENV Data__Directory=/app/data
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Hackathon.Api.dll"]
