# Etap build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

# Kopiuj plik .csproj (jesteœ ju¿ w katalogu projektu)
COPY ["InIT-backend-02.HackArena.csproj", "./"]

# Przywróæ zale¿noœci
RUN dotnet restore "InIT-backend-02.HackArena.csproj"

# Skopiuj ca³¹ zawartoœæ katalogu
COPY . .

# Publikuj z AOT
RUN dotnet publish "InIT-backend-02.HackArena.csproj" -c Release -p:PublishAot=true -o /app/publish

# Etap runtime
FROM mcr.microsoft.com/dotnet/runtime-deps:8.0

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["./InIT-backend-02.HackArena"]
