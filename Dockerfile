FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ServicioTecnicoApp.Dominio/ ServicioTecnicoApp.Dominio/
COPY ServicioTecnicoApp.Api/ ServicioTecnicoApp.Api/
RUN dotnet publish ServicioTecnicoApp.Api -c Release -o /app
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["sh", "-c", "dotnet ServicioTecnicoApp.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
