# Compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion

WORKDIR /src

# Primero los .csproj, para que Docker guarde en caché los paquetes.
COPY Domain/Domain.csproj                 Domain/
COPY Application/Application.csproj       Application/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY Backend/Backend.csproj               Backend/

RUN dotnet restore Backend/Backend.csproj

# Después el resto del código.
COPY Domain/         Domain/
COPY Application/    Application/
COPY Infrastructure/ Infrastructure/
COPY Backend/        Backend/

RUN dotnet publish Backend/Backend.csproj -c Release -o /app/publish

# Imagen final: solo el runtime, para que pese menos.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=compilacion /app/publish .

EXPOSE 8080

# El + es para que acepte conexiones desde fuera del contenedor.
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Backend.dll"]