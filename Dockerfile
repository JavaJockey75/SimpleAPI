# --- Fase 1: Build ---
# Usiamo l'immagine completa di .NET 8 SDK per compilare il nostro progetto.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia prima il file di progetto e ripristina le dipendenze.
# Questo ottimizza la cache di Docker.
COPY *.csproj .
RUN dotnet restore

# Copia il resto dei file sorgente e pubblica l'applicazione.
COPY . .
RUN dotnet publish -c Release -o /app/publish

# --- Fase 2: Final ---
# Partiamo da un'immagine molto più leggera che contiene solo il runtime ASP.NET.
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copia solo l'output della compilazione dalla fase di build.
COPY --from=build /app/publish .

# Definisce il comando da eseguire all'avvio del container.
ENTRYPOINT ["dotnet", "SimpleAPI.dll"]