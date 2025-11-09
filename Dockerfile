# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["GradeService/GradeService.Api/GradeService.Api.csproj", "GradeService/GradeService.Api/"]
COPY ["GradeService/GradeService.Application/GradeService.Application.csproj", "GradeService/GradeService.Application/"]
COPY ["GradeService/GradeService.Domain/GradeService.Domain.csproj", "GradeService/GradeService.Domain/"]
COPY ["GradeService/GradeService.Infrastructure/GradeService.Infrastructure.csproj", "GradeService/GradeService.Infrastructure/"]
COPY ["GradeService/GradeService.Persistence/GradeService.Persistence.csproj", "GradeService/GradeService.Persistence/"]
COPY ["Shared/Shared.Abstractions/Shared.Abstractions.csproj", "Shared/Shared.Abstractions/"]
COPY ["Shared/Shared.DTOs/Shared.DTOs.csproj", "Shared/Shared.DTOs/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Protos/Shared.Protos.csproj", "Shared/Shared.Protos/"]

# Restore dependencies
RUN dotnet restore "GradeService/GradeService.Api/GradeService.Api.csproj"

# Copy all source files
COPY . .

# Build
RUN dotnet build "GradeService/GradeService.Api/GradeService.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "GradeService/GradeService.Api/GradeService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 5002 7002

ENTRYPOINT ["dotnet", "GradeService.Api.dll"]
