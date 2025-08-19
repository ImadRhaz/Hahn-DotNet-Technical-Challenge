# Étape 1: L'environnement de construction
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# On se place dans le dossier Backend pour que les chemins soient corrects
COPY ["Backend/TaskManager.sln", "Backend/"]
COPY ["Backend/src/API/TaskManager.API.csproj", "Backend/src/API/"]
COPY ["Backend/src/Application/TaskManager.Application.csproj", "Backend/src/Application/"]
COPY ["Backend/src/Domain/TaskManager.Domain.csproj", "Backend/src/Domain/"]
COPY ["Backend/src/Infrastructure/TaskManager.Infrastructure.csproj", "Backend/src/Infrastructure/"]
COPY ["Backend/tests/TaskManager.Application.Tests/TaskManager.Tests.csproj", "Backend/tests/TaskManager.Application.Tests/"]

# Restaure les dépendances pour toute la solution
RUN dotnet restore "Backend/TaskManager.sln"

# Copie tout le reste du code
COPY . .
WORKDIR "/source/Backend/src/API"

# Publie l'application
RUN dotnet publish "TaskManager.API.csproj" -c Release -o /app/publish

# Étape 2: L'environnement final d'exécution
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]