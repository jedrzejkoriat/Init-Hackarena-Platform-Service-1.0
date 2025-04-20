# Etap build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

COPY ["InIT-backend-02.HackArena.csproj", "./"]
RUN dotnet restore "InIT-backend-02.HackArena.csproj"

COPY . .
RUN dotnet publish "InIT-backend-02.HackArena.csproj" -c Debug -o /app/publish

# Etap runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000

ENTRYPOINT ["dotnet", "InIT-backend-02.HackArena.dll"]
